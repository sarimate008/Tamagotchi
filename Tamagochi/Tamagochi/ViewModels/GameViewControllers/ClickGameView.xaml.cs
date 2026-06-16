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
using System.Windows.Threading;
using Tamagochi.Views.RoomViews;

namespace Tamagochi.Views.GameViews
{
    /// <summary>
    /// Interaction logic for ClickGameView.xaml
    /// </summary>
    public partial class ClickGameView : UserControl
    {
        int score = 0;
        int timeLeft = 10;
        DispatcherTimer timer = new DispatcherTimer();
        BaseModel _model;

        public ClickGameView(BaseModel model)
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
            _model = model;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            score++;
            ScoreText.Text = $"Points: {score}";
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            TimerText.Text = $"Time: {timeLeft}";

            if (timeLeft <= 0)
            {
                timer.Stop();

                if(score > 50)
                {
                    _model.Happiness.Refresh();
                    MessageBox.Show("Nice! Your pet is happier now!");
                }

                var mainWindow = Application.Current.Windows.OfType<Game>().FirstOrDefault();
                mainWindow?.SwitchGameUserControl(new GardenView(_model));
            }
        }
    }
}
