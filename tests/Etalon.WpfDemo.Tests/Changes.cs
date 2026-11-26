using System.ComponentModel;

namespace Etalon.WpfDemo.Tests;

internal static class Changes
{
    /// <summary>The names of the properties the object reports as changed from now on.</summary>
    public static List<string?> Of(INotifyPropertyChanged source)
    {
        var changed = new List<string?>();
        source.PropertyChanged += (_, e) => changed.Add(e.PropertyName);
        return changed;
    }
}
