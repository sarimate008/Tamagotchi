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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Tamagochi.Views.RoomViews
{
    /// <summary>
    /// Interaction logic for KitchenView.xaml
    /// </summary>
    public partial class KitchenView : UserControl
    {
        private BaseModel _model;
        private Random _random = new Random();

        private void updatePetImage()
        {
            string url;

            if (_model.HungerValue > 5 || _model.ThirstValue > 5) { url = _model.ImagePath; }
            else { url = _model.ImagePath.Split('.')[0] + "_hungry.png"; }

            PetImage.Source = new BitmapImage(
                new Uri(url, UriKind.Relative));
        }

        public KitchenView(BaseModel model)
        {
            InitializeComponent();
            _model = model;
            updatePetImage();
        }

        private void FeedBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_model.HungerValue <= 8)
            {
                _model.Eat();
                updatePetImage();

                int randomEvent = _random.Next(1, 101); 

                if (randomEvent <= 10)
                {
                    _model.Hunger.multiplier = 2;
                    MessageBox.Show("Your animal has gotten food poisoning. From now on, its hunger decreases twice as fast!");
                }
                else if (randomEvent <= 20)
                {
                    _model.Hunger.multiplier = 0.5;
                    MessageBox.Show("Your animal is really full. Its hunger will decrease more slowly for a while!");
                }
                else
                {
                    _model.Hunger.multiplier = 1;
                }
            }
        }

        private void DrinkBtn_Click(object sender, RoutedEventArgs e)
        {
            _model.Drink();
            updatePetImage();
        }
    }
}
