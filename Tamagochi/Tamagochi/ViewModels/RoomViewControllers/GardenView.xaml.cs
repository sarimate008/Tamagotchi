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
using Tamagochi.Views.GameViews;

namespace Tamagochi.Views.RoomViews
{
    /// <summary>
    /// Interaction logic for GardenView.xaml
    /// </summary>
    public partial class GardenView : UserControl
    {
        BaseModel _model;


        public GardenView(BaseModel model)
        {
            InitializeComponent();
            _model = model;
            updatePetImage();
        }

        private void updatePetImage()
        {
            string url;

            if (_model.HappinessValue > 5) { url = _model.ImagePath; }
            else { url = _model.ImagePath.Split('.')[0] + "_sad.png"; }

            PetImage.Source = new BitmapImage(
                new Uri(url, UriKind.Relative));
        }

        private void GameBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_model.AgeValue < 5)
            {
                var mainWindow = Application.Current.Windows.OfType<Game>().FirstOrDefault();
                mainWindow?.SwitchGameUserControl(new ClickGameView(_model));
                mainWindow.SwitchGameUserControl(new ClickGameView(_model));
            }
            else if( _model.AgeValue > 9)
            {
                var mainWindow = Application.Current.Windows.OfType<Game>().FirstOrDefault();
                mainWindow?.SwitchGameUserControl(new CatchGameView(_model));
                mainWindow.SwitchGameUserControl(new CatchGameView(_model));
            }
            else
            {
                var mainWindow = Application.Current.Windows.OfType<Game>().FirstOrDefault();
                mainWindow?.SwitchGameUserControl(new GuessGameView(_model));
                mainWindow.SwitchGameUserControl(new GuessGameView(_model));
            }
            updatePetImage();
        }
    }
}
