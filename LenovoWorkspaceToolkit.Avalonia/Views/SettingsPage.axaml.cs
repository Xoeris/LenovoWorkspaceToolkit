using Avalonia.Controls;

namespace LenovoWorkspaceToolkit.Avalonia.Views;

public partial class SettingsPage : UserControl
{
    public SettingsPage()
    {
        InitializeComponent();
        this.FindControl<ContentControl>("BlurStyleHost")!.Content = Xoeris.Shared.GlassBlur.Picker();
    }
}
