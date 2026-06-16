using Models.Enums;
using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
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
using System.Windows.Threading;
using Tamagochi.CharacterRepository;
using Tamagochi.Views;
using Tamagochi.Views.RoomViews;

namespace Tamagochi
{
    /// <summary>
    /// Interaction logic for Game.xaml
    /// </summary>
    public partial class Game : Window
    {
        private BaseModel _model;
        private SaveManager _saveManager = new SaveManager();
        private DispatcherTimer _timer;
        private bool DeathScreenShowed = false;
        public Game(Pet pet, string name)
        {
            switch (pet)
            {
                case Pet.Red:
                    _model = new RedCat(name);
                    break;
                case Pet.Grey:
                    _model = new GreyCat(name);
                    break;
                case Pet.White:
                    _model = new WhiteCat(name);
                    break;
                default: throw new ArgumentException("Undefined pet");
            }
            InitializeGame();
            _saveManager.Save(_model);
        }

        public Game(BaseModel model)
        {
            _model = model;
            InitializeGame();
        }

        private void InitializeGame()
        {
            InitializeComponent();

            _model.Died += ShowDeathView;

            PetImage.Source = new BitmapImage(
                new Uri(_model.ImagePath!, UriKind.Relative));

            ((App)Application.Current).CurrentCharacter = _model;

            DataContext = _model;

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _model.Update();
        }

        private void Bedroom_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new BedroomView(_model);
        }

        private void Kitchen_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new KitchenView(_model);
        }
        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            GameSelector menu = new GameSelector();
            _saveManager.Save(_model);
            menu.Show();

            this.Close();
        }

        private void Garden_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GardenView(_model);
        }

        public void SwitchGameUserControl(UserControl userControl)
        {
            MainContent.Content = null;
            MainContent.Content = userControl;
        }

        public void ShowDeathView()
        {
            Dispatcher.Invoke(() =>
            {
                if (!DeathScreenShowed)
                {
                    DeathScreenShowed = true;
                    var deathWindow = new DeathView();

                    _saveManager.Delete(_model.Id);

                    deathWindow.Show();
                    this.Close();
                }
            });
        }
    }
}
