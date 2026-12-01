[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$fixtureRoot = Join-Path $projectRoot ('.artifacts/publish-preflight/' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path (Join-Path $fixtureRoot 'scripts') -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Publish.ps1') -Destination (Join-Path $fixtureRoot 'scripts/Publish.ps1')
$savedEnvironment = @{}
foreach ($name in @('DOTNET_CLI_HOME', 'DOTNET_CLI_TELEMETRY_OPTOUT', 'DOTNET_NOLOGO')) {
    $savedEnvironment[$name] = [Environment]::GetEnvironmentVariable($name, 'Process')
}
$dotnetProbe = @{ Called = $false }
function dotnet {
    $dotnetProbe.Called = $true
    throw 'TEST_DOTNET_BOUNDARY'
}
try {
    $passed = 0
    foreach ($kind in @('publish', 'archive', 'checksum')) {
        foreach ($asDirectory in @($false, $true)) {
            $outputName = "$kind-$asDirectory"
            $publishPath = Join-Path $fixtureRoot ".artifacts/publish/$outputName"
            $archivePath = Join-Path $fixtureRoot ".artifacts/ProtocolLatencyAnalyzer-0.1.0-$outputName.zip"
            $checksumPath = "$archivePath.sha256"
            $target = switch ($kind) { publish { $publishPath }; archive { $archivePath }; checksum { $checksumPath } }
            New-Item -ItemType Directory -Path (Split-Path -Parent $target) -Force | Out-Null
            if ($asDirectory) {
                New-Item -ItemType Directory -Path $target | Out-Null
                $sentinel = Join-Path $target 'retained.txt'
            } else { $sentinel = $target }
            [IO.File]::WriteAllText($sentinel, 'Existing release evidence must survive.')
            $before = (Get-FileHash -LiteralPath $sentinel).Hash
            $dotnetProbe = @{ Called = $false }
            $message = ''
            try { & (Join-Path $fixtureRoot 'scripts/Publish.ps1') -OutputName $outputName }
            catch { $message = $_.Exception.Message }
            if ($message -notlike 'Publish *exists.*') { throw "Expected collision rejection for $kind/$asDirectory; got: $message" }
            if ($dotnetProbe.Called) { throw "Publish ran before rejecting $kind/$asDirectory." }
            if ((Get-FileHash -LiteralPath $sentinel).Hash -ne $before) { throw 'Existing evidence changed.' }
            foreach ($other in @($publishPath, $archivePath, $checksumPath)) {
                if ($other -ne $target -and (Test-Path -LiteralPath $other)) { throw "Unexpected output: $other" }
            }
            $passed++
        }
    }
    $dotnetProbe = @{ Called = $false }
    $message = ''
    try { & (Join-Path $fixtureRoot 'scripts/Publish.ps1') -OutputName 'fresh' }
    catch { $message = $_.Exception.Message }
    if (-not $dotnetProbe.Called -or $message -ne 'TEST_DOTNET_BOUNDARY') { throw 'Fresh output did not reach the publish boundary.' }
    $passed++
    Write-Output "$passed publish-preflight cases passed; no SDK, package, GUI or network operation executed."
    Write-Output "Retained fixtures: $fixtureRoot"
} finally {
    foreach ($name in $savedEnvironment.Keys) {
        [Environment]::SetEnvironmentVariable($name, $savedEnvironment[$name], 'Process')
    }
}
