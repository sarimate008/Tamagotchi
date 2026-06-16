using Models.Enums;
using System;
using System.Windows;
using System.Windows.Media;
using Tamagochi.Views;

namespace Tamagochi
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MenuWindow : Window
    {
        public Pet selectedPetState;
        private bool isPetSelected = false;

        public MenuWindow()
        {
            InitializeComponent();
        }

        private void ResetCardBackgrounds()
        {
            RedCard.Background = Brushes.White;
            WhiteCard.Background = Brushes.White;
            GreyCard.Background = Brushes.White;

            RedCard.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E5DED3"));
            WhiteCard.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E5DED3"));
            GreyCard.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E5DED3"));
        }

        private void CharacterSelectBtn1_Click(object sender, RoutedEventArgs e)
        {
            selectedPetState = Pet.Red;
            SelectedPet.Content = "Red";
            isPetSelected = true;

            ResetCardBackgrounds();
            RedCard.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE7C2"));
            RedCard.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0B84B"));
        }

        private void CharacterSelectBtn2_Click(object sender, RoutedEventArgs e)
        {
            selectedPetState = Pet.White;
            SelectedPet.Content = "White";
            isPetSelected = true;

            ResetCardBackgrounds();
            WhiteCard.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAF2FF"));
            WhiteCard.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6AA9FF"));
        }

        private void CharacterSelectBtn3_Click(object sender, RoutedEventArgs e)
        {
            selectedPetState = Pet.Grey;
            SelectedPet.Content = "Grey";
            isPetSelected = true;

            ResetCardBackgrounds();
            GreyCard.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECECEC"));
            GreyCard.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9A9A9A"));
        }

        private void NextBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!isPetSelected)
            {
                MessageBox.Show("Select a pet!");
                return;
            }

            if (NameTextBox.Text == String.Empty)
            {
                MessageBox.Show("Enter a name");
                return;
            }

            Game gameWindow = new Game(selectedPetState, NameTextBox.Text);
            gameWindow.Show();
            this.Close();
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            GameSelector selector = new GameSelector();
            selector.Show();
            this.Close();
        }
    }
}