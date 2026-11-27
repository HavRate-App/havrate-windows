using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

namespace HavRate.WinUI3.Controls;

[ContentProperty(Name = nameof(ActionContent))]
public sealed partial class SettingsCard : UserControl
{
    public static readonly DependencyProperty HeaderProperty =
        DependencyProperty.Register(
            nameof(Header),
            typeof(string),
            typeof(SettingsCard),
            new PropertyMetadata(string.Empty, OnPropertyChanged));

    public static readonly DependencyProperty DescriptionProperty =
        DependencyProperty.Register(
            nameof(Description),
            typeof(string),
            typeof(SettingsCard),
            new PropertyMetadata(string.Empty, OnPropertyChanged));

    public static readonly DependencyProperty IconGlyphProperty =
        DependencyProperty.Register(
            nameof(IconGlyph),
            typeof(string),
            typeof(SettingsCard),
            new PropertyMetadata(string.Empty, OnPropertyChanged));

    public static readonly DependencyProperty ActionContentProperty =
        DependencyProperty.Register(
            nameof(ActionContent),
            typeof(object),
            typeof(SettingsCard),
            new PropertyMetadata(null, OnPropertyChanged));

    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public string Description
    {
        get => (string)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public string IconGlyph
    {
        get => (string)GetValue(IconGlyphProperty);
        set => SetValue(IconGlyphProperty, value);
    }

    public object? ActionContent
    {
        get => GetValue(ActionContentProperty);
        set => SetValue(ActionContentProperty, value);
    }

    public SettingsCard()
    {
        InitializeComponent();
        Loaded += (_, _) => SyncVisuals();
    }

    private static void OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SettingsCard card)
        {
            card.SyncVisuals();
        }
    }

    private void SyncVisuals()
    {
        if (HeaderText == null) return;

        HeaderText.Text = Header ?? string.Empty;

        bool hasDescription = !string.IsNullOrWhiteSpace(Description);
        DescriptionText.Text = Description ?? string.Empty;
        DescriptionText.Visibility = hasDescription ? Visibility.Visible : Visibility.Collapsed;

        bool hasIcon = !string.IsNullOrEmpty(IconGlyph);
        IconElement.Glyph = IconGlyph ?? string.Empty;
        IconElement.Visibility = hasIcon ? Visibility.Visible : Visibility.Collapsed;

        ActionHost.Content = ActionContent;
    }
}
