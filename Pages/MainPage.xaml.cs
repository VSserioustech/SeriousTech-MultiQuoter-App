namespace SeriousTech.MultiQuoter.App.Pages;

public partial class MainPage : ContentPage
{
    private static readonly Uri PortalUri = new("https://portal-qa.seriouseguros.com.mx/", UriKind.Absolute);

    public MainPage()
    {
        InitializeComponent();
        LoadPortal();
    }

    private void LoadPortal()
    {
        StatusLabel.IsVisible = false;
        RetryButton.IsVisible = false;
        LoadingOverlay.IsVisible = true;
        PortalWebView.Source = new UrlWebViewSource
        {
            Url = PortalUri.AbsoluteUri
        };
    }

    private void PortalWebView_Navigating(object? sender, WebNavigatingEventArgs e)
    {
        StatusLabel.IsVisible = false;
        RetryButton.IsVisible = false;
        LoadingOverlay.IsVisible = true;
    }

    private void PortalWebView_Navigated(object? sender, WebNavigatedEventArgs e)
    {
        if (e.Result == WebNavigationResult.Success)
        {
            LoadingOverlay.IsVisible = false;
            return;
        }

        StatusLabel.Text = "No se pudo cargar el portal. Revisa la conexion e intenta de nuevo.";
        StatusLabel.IsVisible = true;
        RetryButton.IsVisible = true;
        LoadingOverlay.IsVisible = true;
    }

    private void RetryButton_Clicked(object? sender, EventArgs e)
    {
        LoadPortal();
    }
}
