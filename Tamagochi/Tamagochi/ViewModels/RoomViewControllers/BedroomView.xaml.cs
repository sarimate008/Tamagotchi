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
    /// Interaction logic for BedroomView.xaml
    /// </summary>
    public partial class BedroomView : UserControl
    {
        private BaseModel _model;

        private void updatePetImage()
        {
            string url;

            if (_model.SleepValue > 5) { url = _model.ImagePath; }
            else { url = _model.ImagePath.Split('.')[0] + "_eep.png"; }

            PetImage.Source = new BitmapImage(
                new Uri(url, UriKind.Relative));
        }
        public BedroomView(BaseModel model)
        {
            InitializeComponent();
            _model = model;
            updatePetImage();
        }

        private void SleepBtn_Click(object sender, RoutedEventArgs e)
        {
            _model.SleepNow();
            updatePetImage();
        }
    }
}
