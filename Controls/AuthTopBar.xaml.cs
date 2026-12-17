using System.Windows.Input;

namespace SWT_project_advance_mobapp.Controls;

public partial class AuthTopBar : ContentView
{
    public static readonly BindableProperty BackCommandProperty =
        BindableProperty.Create(nameof(BackCommand), typeof(ICommand), typeof(AuthTopBar));

    public ICommand? BackCommand
    {
        get => (ICommand?)GetValue(BackCommandProperty);
        set => SetValue(BackCommandProperty, value);
    }

    public AuthTopBar()
    {
        InitializeComponent();
    }
}
