param(
    [string]$Project = 'src/Etalon',
    [string]$Output = 'artifacts/packages',
    # A release stamps its version on the package; without one the package carries the version in Directory.Build.props.
    [string]$Version = ''
)
# Builds the library and packs it: $Output/Etalon.<version>.nupkg and the matching .snupkg with the symbols.
$ErrorActionPreference = 'Stop'
# A version NuGet would rewrite or refuse is stopped here: 1.0.0-beta.01 fails in the restore with an error that
# names nothing and leaves the lock files of src rewritten. The same pattern is in .github/workflows/release.yml.
$pattern = '^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-(0|[1-9][0-9]*|[0-9]*[A-Za-z-][0-9A-Za-z-]*)(\.(0|[1-9][0-9]*|[0-9]*[A-Za-z-][0-9A-Za-z-]*))*)?$'
if ($Version -and $Version -cnotmatch $pattern) {
    throw "Invalid version: '$Version' (expected e.g. 1.0.0 or 1.0.0-beta.1, no leading zeros)"
}
$repoRoot = Split-Path $PSScriptRoot -Parent
Push-Location $repoRoot
try {
    if (Test-Path -LiteralPath $Output) { Remove-Item -LiteralPath $Output -Recurse -Force }
    $stamp = @(if ($Version) { "-p:Version=$Version" })
    dotnet pack $Project -c Release -p:RestoreLockedMode=true @stamp -o $Output
    if ($LASTEXITCODE -ne 0) { throw "dotnet pack failed ($LASTEXITCODE)." }
}
finally {
    Pop-Location
}
