using System.Net;
using System.Net.Sockets;
using ProtocolLatencyAnalyzer.Core;

namespace ProtocolLatencyAnalyzer.Infrastructure;

/// <summary>One explicitly bound IPv4 connection, without DNS, payloads or retries.</summary>
public sealed class SocketTcpConnectTransport : ITcpConnectTransport
{
    public IConnectAttempt CreateAttempt(IPAddress sourceAddress, IPEndPoint destination)
    {
        ArgumentNullException.ThrowIfNull(sourceAddress);
        ArgumentNullException.ThrowIfNull(destination);
        if (sourceAddress.AddressFamily != AddressFamily.InterNetwork || destination.AddressFamily != AddressFamily.InterNetwork)
            throw new ArgumentException("Only IPv4 endpoints are supported.");
        var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        try
        {
            socket.Bind(new IPEndPoint(sourceAddress, 0));
            return new Attempt(socket, destination);
        }
        catch { socket.Dispose(); throw; }
    }

    private sealed class Attempt(Socket socket, IPEndPoint destination) : IConnectAttempt
    {
        private Task<TcpConnectEvidence>? completion;

        public Task<TcpConnectEvidence> ConnectAsync(CancellationToken cancellationToken)
        {
            if (completion is not null) throw new InvalidOperationException("A connection attempt can only start once.");
            completion = ConnectCoreAsync(cancellationToken);
            return completion;
        }

        private async Task<TcpConnectEvidence> ConnectCoreAsync(CancellationToken cancellationToken)
        {
            await socket.ConnectAsync(destination, cancellationToken).ConfigureAwait(false);
            // Read observed endpoints before disposal; never synthesize observed evidence from requests.
            return new(Snapshot(() => socket.LocalEndPoint), Snapshot(() => socket.RemoteEndPoint));
        }

        private static TcpEndpoint? Snapshot(Func<EndPoint?> readEndpoint)
        {
            try
            {
                return readEndpoint() is IPEndPoint ip ? new(ip.Address.ToString(), ip.Port) : null;
            }
            catch (Exception error) when (error is SocketException or ObjectDisposedException or InvalidOperationException)
            {
                // Connect completed; unavailable endpoint evidence is not a failed connection.
                // Let the executor reject unqualified success without inventing observed values.
                return null;
            }
        }

        public void Abort() => socket.Dispose();

        public async ValueTask DisposeAsync()
        {
            socket.Dispose();
            if (completion is not null)
            {
                try { await completion.ConfigureAwait(false); }
                catch (Exception) { /* The executor classifies the terminal result and observes this fault. */ }
            }
        }
    }
}
