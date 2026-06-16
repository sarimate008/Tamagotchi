using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Tamagochi.CharacterRepository;

namespace Tamagochi.Views
{
    /// <summary>
    /// Interaction logic for LoadGameWindow.xaml
    /// </summary>
    public partial class LoadGameWindow : Window
    {
        private SaveManager saveManager = new SaveManager();
        
        public LoadGameWindow()
        {
            InitializeComponent();
            List<BaseModel> characters = saveManager.GetCharacters();
            SavedCharacterListBox.ItemsSource = characters;
        }

        private void SavedCharacterListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            BaseModel selected = (BaseModel)SavedCharacterListBox.SelectedItem;

            if (selected != null)
            {
                selected.LastPlayed = DateTime.Now;
                saveManager.Update(selected);

                Game gameWindow = new Game(selected);
                gameWindow.Show();
                this.Close();
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is BaseModel character)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete {character.Name}?",
                    "Delete save",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    saveManager.Delete(character.Id);
                    SavedCharacterListBox.ItemsSource = null;
                    SavedCharacterListBox.ItemsSource = saveManager.GetCharacters();
                }
            }
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            GameSelector selector = new GameSelector();
            selector.Show();
            this.Close();
        }
    }
}
