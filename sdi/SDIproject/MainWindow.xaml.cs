using System.Windows;
namespace SDIproject
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            FrameArea.Navigate(new CharactersPage());
        }
        private void Characters_Click(object sender, RoutedEventArgs e)
        {
            FrameArea.Navigate(new CharactersPage());
        }
        private void Shop_Click(object sender, RoutedEventArgs e)
        {
            FrameArea.Navigate(new ShopPage());
        }
    }
}
