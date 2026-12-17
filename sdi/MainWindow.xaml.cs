using System;
using System.Windows;
using System.Windows.Controls;

namespace SDIproject
{
    public partial class MainWindow : Window
    {
        private StackPanel _stackSelectedEl;

        public MainWindow()
        {
            InitializeComponent();
            _stackSelectedEl = StackCharacters;
            FrameArea.Navigate(new CharactersPage());
        }

        private void SwithSelect(object sender, RoutedEventArgs e)
        {
            _stackSelectedEl.Style = (Style)FindResource("ElMenu");
            Button selectedButton = (Button)sender;

            if (selectedButton == BtnCharacters)
            {
                _stackSelectedEl = StackCharacters;
                FrameArea.Navigate(new CharactersPage());
            }
            else if (selectedButton == BtnShop)
            {
                _stackSelectedEl = StackShop;
                FrameArea.Navigate(new ShopPage());
            }

            _stackSelectedEl.Style = (Style)FindResource("SelectedButtonMenu");
        }
    }
}