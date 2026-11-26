using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Running;

// Each benchmark of a quantity stands beside the same work on bare doubles, its baseline, so the Ratio column is what
// the type costs. Each does its work over a thousand readings, because one operation is too quick to time. Run it in
// Release:
//   dotnet run -c Release --project tests/Etalon.Benchmarks -- --filter *              everything
//   dotnet run -c Release --project tests/Etalon.Benchmarks -- --filter *Operator*     one class
//   dotnet run -c Release --project tests/Etalon.Benchmarks -- --list flat             the names
// Add --job short for a quick pass.
var config = DefaultConfig.Instance
    .AddDiagnoser(MemoryDiagnoser.Default)
    .AddColumn(CategoriesColumn.Default)
    .AddLogicalGroupRules(BenchmarkLogicalGroupRule.ByCategory);

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, config);
