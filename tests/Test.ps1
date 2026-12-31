param(
    [Parameter(Mandatory)][string]$Compiler,
    [string]$RuntimeDir = "$env:ProgramFiles\dotnet\shared\Microsoft.NETCore.App\6.0.36"
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$output = Join-Path $root 'obj\tests'
New-Item -ItemType Directory -Force -Path $output | Out-Null
$references = 'System.Private.CoreLib','System.Runtime','System.Collections','System.Console','netstandard' |
    ForEach-Object { "/reference:$RuntimeDir\$_.dll" }
$suite = Join-Path $output 'RadialGearTests.dll'
& dotnet $Compiler /nologo /noconfig /nostdlib+ /warnaserror+ "/out:$suite" @references `
    "$root\src\RadialGearRules.cs" "$PSScriptRoot\GameDoubles.cs" "$PSScriptRoot\RadialGearTests.cs"
if ($LASTEXITCODE) { throw "Test compilation failed with exit code $LASTEXITCODE." }
$version = Split-Path $RuntimeDir -Leaf
@"
{"runtimeOptions":{"tfm":"net6.0","framework":{"name":"Microsoft.NETCore.App","version":"$version"}}}
"@ | Set-Content -LiteralPath "$output\RadialGearTests.runtimeconfig.json" -Encoding ASCII
& dotnet $suite
if ($LASTEXITCODE) { throw "Radial gear tests failed with exit code $LASTEXITCODE." }
