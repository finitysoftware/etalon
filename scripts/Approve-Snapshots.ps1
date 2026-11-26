# Writes what the library does now over the approved lists of the operators, of the runtime results and of the
# chains that end across a conversion, in tests/Etalon.Tests/Snapshots, then shows which of them changed. Review the
# diff before committing it: the lists are what the tests hold the library to. The numbers of PhysicalQuantityType
# are not rewritten, because a number must never change; a new member is added to its list by hand.
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
Push-Location $repoRoot
try {
    $env:ETALON_APPROVE = '1'
    & dotnet test 'tests/Etalon.Tests' --filter 'FullyQualifiedName~Operators_AreTheApprovedOnes|FullyQualifiedName~RuntimeResultsTests|FullyQualifiedName~ChainsAcrossAConversionTests'
    if ($LASTEXITCODE -ne 0) { throw "dotnet test failed ($LASTEXITCODE)." }
    & git diff --stat -- 'tests/Etalon.Tests/Snapshots'
}
finally {
    Remove-Item Env:ETALON_APPROVE -ErrorAction SilentlyContinue
    Pop-Location
}
