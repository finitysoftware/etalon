using System.Windows;
using System.Windows.Controls;

namespace Etalon.WpfDemo.Views.Behaviors;

// Puts the caret after the text when a text box takes the focus, by the keyboard or by a click. A number is typed on
// from its end, and a click into the empty part of a right-aligned box would otherwise put the caret before it. A
// click into a box that already has the focus places the caret where it was clicked, as usual.
public static class CaretAtEnd
{
    public static readonly DependencyProperty OnFocusProperty = DependencyProperty.RegisterAttached(
        "OnFocus", typeof(bool), typeof(CaretAtEnd), new PropertyMetadata(false, Attach));

    public static bool GetOnFocus(TextBox box) => (bool)box.GetValue(OnFocusProperty);

    public static void SetOnFocus(TextBox box, bool value) => box.SetValue(OnFocusProperty, value);

    private static void Attach(DependencyObject target, DependencyPropertyChangedEventArgs e)
    {
        var box = (TextBox)target;
        box.GotKeyboardFocus += (_, _) => box.CaretIndex = box.Text.Length;
        box.PreviewMouseLeftButtonDown += (_, click) =>
        {
            if (box.IsKeyboardFocusWithin) return;

            // The click that brings the focus stops here, or the box would move the caret to where it landed.
            box.Focus();
            click.Handled = true;
        };
    }
}
