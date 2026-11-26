using System.Runtime.CompilerServices;

namespace Etalon.Tests.Snapshots;

/// <summary>
/// A list of lines kept beside the tests, which a test compares with what the library does. With the environment
/// variable ETALON_APPROVE set, as scripts/Approve-Snapshots.ps1 sets it, a test writes what it found over the list
/// instead, and the change is reviewed as a diff before it is committed.
/// </summary>
internal static class ApprovedList
{
    public static string[] Read(string fileName, string[] found)
    {
        if (Environment.GetEnvironmentVariable("ETALON_APPROVE") is null)
            return File.ReadAllLines(Path.Combine(TestContext.CurrentContext.TestDirectory, "Snapshots", fileName));

        File.WriteAllLines(Path.Combine(SourceDirectory(), fileName), found);
        return found;
    }

    private static string SourceDirectory([CallerFilePath] string thisFile = "") => Path.GetDirectoryName(thisFile)!;
}
