[CmdletBinding()]
param(
    [ValidateSet("x86", "x64", "ARM64")]
    [string]$Platform = "x64",

    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

$root = Resolve-Path (Join-Path $PSScriptRoot "..")
$projectPath = Join-Path $root "CurrencyWidget.WinUI.csproj"
$publishPath = Join-Path $root "publish"
$expectedExe = Join-Path $publishPath "CurrencyWidget.WinUI.exe"
$flagsPath = Join-Path $publishPath "Assets\Flags"

Write-Host "Stopping running CurrencyWidget.WinUI instances..."
$runningProcesses = @(Get-Process -Name "CurrencyWidget.WinUI" -ErrorAction SilentlyContinue)
if ($runningProcesses.Count -gt 0) {
    $runningProcesses | Stop-Process -Force
    Wait-Process -Id $runningProcesses.Id -Timeout 10 -ErrorAction SilentlyContinue
}

function Remove-DirectoryWithRetry {
    param(
        [Parameter(Mandatory = $true)]
        [string]$Path
    )

    for ($attempt = 1; $attempt -le 5; $attempt++) {
        try {
            Remove-Item -LiteralPath $Path -Recurse -Force
            return
        }
        catch {
            if ($attempt -eq 5) {
                throw
            }

            Start-Sleep -Milliseconds (250 * $attempt)
        }
    }
}

if (Test-Path -LiteralPath $publishPath) {
    $resolvedPublishPath = Resolve-Path -LiteralPath $publishPath
    if (-not $resolvedPublishPath.Path.StartsWith($root.Path, [StringComparison]::OrdinalIgnoreCase)) {
        throw "Publish path is outside the project root: $resolvedPublishPath"
    }

    Remove-DirectoryWithRetry -Path $publishPath
}

Write-Host "Publishing $Configuration/$Platform..."
dotnet publish $projectPath -p:Platform=$Platform -c $Configuration
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed with exit code $LASTEXITCODE"
}

if (Test-Path -LiteralPath (Join-Path $publishPath "build")) {
    throw "Unexpected publish/build directory found."
}

if (Test-Path -LiteralPath (Join-Path $publishPath "obj")) {
    throw "Unexpected publish/obj directory found."
}

if (-not (Test-Path -LiteralPath $expectedExe)) {
    throw "CurrencyWidget.WinUI.exe was not found in publish output."
}

if (-not (Test-Path -LiteralPath $flagsPath)) {
    throw "Assets/Flags was not found in publish output."
}

Write-Host "Publish complete:"
Write-Host $expectedExe
