namespace NOVA_Design;

public partial class MainWindow : System.Windows.Window
{
    public MainWindow()
    {
        InitializeComponent();
        ShowPage("Home");
    }

    private void ShowPage(string page)
    {
        HomePage.Visibility = page == "Home" ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        FilesPage.Visibility = page == "Files" ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        FavoritesPage.Visibility = page == "Favorites" ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        NotificationsPage.Visibility = page == "Notifications" ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        SettingsPage.Visibility = page == "Settings" ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;

        SetNavState(HomeNav, page == "Home");
        SetNavState(FilesNav, page == "Files");
        SetNavState(FavoritesNav, page == "Favorites");
        SetNavState(NotificationsNav, page == "Notifications");
        SetNavState(SettingsNav, page == "Settings");
    }

    private static void SetNavState(System.Windows.Controls.Button button, bool active)
    {
        button.Background = active
            ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(48, 62, 75))
            : System.Windows.Media.Brushes.Transparent;
        button.Foreground = active
            ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(168, 221, 245))
            : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(170, 179, 191));
    }

    private void HomeNav_Click(object sender, System.Windows.RoutedEventArgs e) => ShowPage("Home");
    private void FilesNav_Click(object sender, System.Windows.RoutedEventArgs e) => ShowPage("Files");
    private void FavoritesNav_Click(object sender, System.Windows.RoutedEventArgs e) => ShowPage("Favorites");
    private void NotificationsNav_Click(object sender, System.Windows.RoutedEventArgs e) => ShowPage("Notifications");
    private void SettingsNav_Click(object sender, System.Windows.RoutedEventArgs e) => ShowPage("Settings");
}
