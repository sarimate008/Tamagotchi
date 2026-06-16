using Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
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
using Tamagochi.Views.RoomViews;

namespace Tamagochi.Views.GameViews
{
    /// <summary>
    /// Interaction logic for GuessGameView.xaml
    /// </summary>
    public partial class GuessGameView : UserControl
    {
        int number;
        Random rand = new Random();
        BaseModel _model;

        public GuessGameView(BaseModel model)
        {
            InitializeComponent();
            number = rand.Next(1, 101);
            _model = model;
        }

        private void Guess_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(InputBox.Text, out int guess))
            {
                ResultText.Text = "Please enter a valid number!";
                return;
            }

            if (guess < 1 || guess > 100)
            {
                ResultText.Text = "Enter a number between 1 and 100!";
                return;
            }

            if (guess < number)
            {
                ResultText.Text = "Higher!";
            }
            else if (guess > number)
            {
                ResultText.Text = "Lower!";
            }
            else
            {
                ResultText.Text = "Correct!";

                _model.Happiness.Refresh();
                MessageBox.Show("Nice! Your pet is happier now!");

                var mainWindow = Application.Current.Windows.OfType<Game>().FirstOrDefault();
                mainWindow?.SwitchGameUserControl(new GardenView(_model));
            }

            InputBox.Clear();
        }
    }
}
