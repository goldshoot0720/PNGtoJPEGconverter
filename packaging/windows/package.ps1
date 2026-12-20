param(
    [Parameter(Mandatory)][string]$Version,
    [Parameter(Mandatory)][ValidateSet('x64', 'arm64')][string]$Arch
)
$ErrorActionPreference = 'Stop'
$root = Join-Path $PSScriptRoot '../../artifacts/gui'
$zip = Join-Path $root "PngToJpegConverter-v$Version-win-$Arch.zip"
Compress-Archive -LiteralPath "$root/publish/PngToJpegConverter.exe" -DestinationPath $zip -Force
$install = Join-Path $root ([guid]::NewGuid().ToString())
Expand-Archive -LiteralPath $zip -DestinationPath $install
$exe = Join-Path $install 'PngToJpegConverter.exe'

# Verify the native PE architecture even when x64 emulation is available.
Add-Type -AssemblyName System.Reflection.Metadata
$reader = [System.Reflection.PortableExecutable.PEReader]::new([IO.File]::OpenRead($exe))
try {
    $machine = $reader.PEHeaders.CoffHeader.Machine.ToString()
    $expected = if ($Arch -eq 'x64') { 'Amd64' } else { 'Arm64' }
    if ($machine -ne $expected) { throw "Expected $expected, got $machine" }
} finally { $reader.Dispose() }

Add-Type -AssemblyName System.Drawing
$icon = [System.Drawing.Icon]::ExtractAssociatedIcon($exe)
$bitmap = $icon.ToBitmap()
$pixel = $bitmap.GetPixel([int]($bitmap.Width / 7), [int]($bitmap.Height / 2))
$bitmap.Dispose()
$icon.Dispose()
if ($pixel.B -le $pixel.R -or $pixel.R -le $pixel.G) { throw 'Expected the purple Framepress icon.' }

$app = Start-Process -FilePath $exe -PassThru
try {
    $timeout = [DateTime]::UtcNow.AddSeconds(60)
    do {
        Start-Sleep -Milliseconds 300
        $app.Refresh()
        if ($app.HasExited) { throw "App exited with code $($app.ExitCode)." }
    } while (!$app.MainWindowTitle -and [DateTime]::UtcNow -lt $timeout)
    if ($app.MainWindowTitle -notlike 'Framepress*') { throw 'Framepress window did not appear.' }
} finally {
    if (!$app.HasExited) { $app.Kill() }
}
$test = Start-Process -FilePath $exe -ArgumentList '--self-test' -PassThru
if (!$test.WaitForExit(90000)) { $test.Kill(); throw 'GUI self-test timed out.' }
if ($test.ExitCode -ne 0) { throw "GUI self-test failed with code $($test.ExitCode)." }
Write-Host 'PNG and TIFF previews and both 256x256 JPEGs verified.'
