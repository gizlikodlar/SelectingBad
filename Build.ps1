param(
    [Parameter(Mandatory = $true)]
    [string]$GameDir,
    [string]$RuntimeDir,
    [string]$Compiler,
    [string]$ModSettingsPath = (Join-Path $GameDir 'Mods\ModSettings.dll')
)

$ErrorActionPreference = 'Stop'
if (-not $RuntimeDir) {
    $runtime = dotnet --list-runtimes | Where-Object { $_ -match '^Microsoft\.NETCore\.App 6\.' } | Select-Object -Last 1
    if ($runtime -notmatch '^Microsoft\.NETCore\.App (\S+) \[(.+)\]$') {
        throw 'Install the .NET 6 runtime or pass its directory with -RuntimeDir.'
    }
    $RuntimeDir = Join-Path $Matches[2] $Matches[1]
}

if (-not $Compiler) {
    $sdk = dotnet --list-sdks | Select-Object -Last 1
    if ($sdk -notmatch '^(\S+) \[(.+)\]$') {
        throw 'Install a .NET SDK or pass the path to Roslyn csc.dll with -Compiler.'
    }
    $Compiler = Join-Path $Matches[2] (Join-Path $Matches[1] 'Roslyn\bincore\csc.dll')
}

$loader = Join-Path $GameDir 'MelonLoader\net6'
$interop = Join-Path $GameDir 'MelonLoader\Il2CppAssemblies'
$references = @(
    (Join-Path $RuntimeDir 'System.Private.CoreLib.dll')
    (Join-Path $RuntimeDir 'System.Runtime.dll')
    (Join-Path $RuntimeDir 'System.Collections.dll')
    (Join-Path $RuntimeDir 'netstandard.dll')
    (Join-Path $loader 'MelonLoader.dll')
    (Join-Path $loader '0Harmony.dll')
    (Join-Path $loader 'Il2CppInterop.Runtime.dll')
    (Join-Path $interop 'Assembly-CSharp.dll')
    (Join-Path $interop 'Il2Cppmscorlib.dll')
    (Join-Path $interop 'UnityEngine.CoreModule.dll')
    (Join-Path $interop 'UnityEngine.IMGUIModule.dll')
    (Join-Path $interop 'UnityEngine.TextRenderingModule.dll')
    (Join-Path $interop 'Il2CppTLD.Addressables.dll')
    (Join-Path $interop 'Il2CppTLD.IntBackedUnit.dll')
    (Join-Path $interop 'Unity.Addressables.dll')
    (Join-Path $interop 'Unity.ResourceManager.dll')
    $ModSettingsPath
) | ForEach-Object { "/reference:$_" }

$output = Join-Path $PSScriptRoot 'dist'
New-Item -ItemType Directory -Force -Path $output | Out-Null
$source = @(Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'src') -Filter '*.cs' | ForEach-Object FullName)
& dotnet $Compiler /nologo /noconfig /nostdlib+ /target:library /optimize+ /deterministic+ /warnaserror+ "/out:$output\SelectingBad.dll" @references @source
if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE."
}
Get-Item -LiteralPath "$output\SelectingBad.dll"
