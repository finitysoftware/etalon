using System.Windows;
using System.Windows.Controls;

namespace Etalon.WpfDemo.Views.Controls;

// A card for one group of formulas: its title, the formula as it is written on paper and the code that computes it,
// around the quantities, which are its content. The theme gives it its look.
public sealed class FormulaCard : ContentControl
{
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(FormulaCard));

    public static readonly DependencyProperty FormulaProperty = DependencyProperty.Register(nameof(Formula), typeof(string), typeof(FormulaCard));

    public static readonly DependencyProperty CodeProperty = DependencyProperty.Register(nameof(Code), typeof(string), typeof(FormulaCard));

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Formula
    {
        get => (string)GetValue(FormulaProperty);
        set => SetValue(FormulaProperty, value);
    }

    public string Code
    {
        get => (string)GetValue(CodeProperty);
        set => SetValue(CodeProperty, value);
    }
}
