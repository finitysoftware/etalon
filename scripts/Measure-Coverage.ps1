param(
    [string]$Configuration = 'Release',
    [string]$Output = 'artifacts/coverage',
    [switch]$NoBuild
)
# Runs the tests with coverlet, turns the Cobertura file into a report with ReportGenerator
# and prints the summary. Output: $Output/raw (Cobertura), $Output/report (HTML, Summary.txt,
# SummaryGithub.md, Cobertura.xml).
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
Push-Location $repoRoot
try {
    $raw = Join-Path $Output 'raw'
    $report = Join-Path $Output 'report'
    foreach ($directory in @($raw, $report)) {
        if (Test-Path -LiteralPath $directory) { Remove-Item -LiteralPath $directory -Recurse -Force }
    }
    $arguments = @('test', 'Etalon.sln', '-c', $Configuration, '--collect', 'XPlat Code Coverage',
        '--settings', 'coverage.runsettings', '--results-directory', $raw)
    if ($NoBuild) { $arguments += '--no-build' }
    & dotnet @arguments
    if ($LASTEXITCODE -ne 0) { throw "dotnet test failed ($LASTEXITCODE)." }

    & dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw "dotnet tool restore failed ($LASTEXITCODE)." }
    $reports = Get-ChildItem -LiteralPath $raw -Recurse -Filter 'coverage.cobertura.xml' | ForEach-Object { $_.FullName }
    if ($reports.Count -eq 0) { throw 'No coverage.cobertura.xml was produced.' }
    & dotnet reportgenerator "-reports:$($reports -join ';')" "-targetdir:$report" `
        '-reporttypes:Html;TextSummary;MarkdownSummaryGithub;Cobertura' '-assemblyfilters:+Etalon' '-verbosity:Warning'
    if ($LASTEXITCODE -ne 0) { throw "reportgenerator failed ($LASTEXITCODE)." }
    Get-Content -LiteralPath (Join-Path $report 'Summary.txt')
}
finally {
    Pop-Location
}
