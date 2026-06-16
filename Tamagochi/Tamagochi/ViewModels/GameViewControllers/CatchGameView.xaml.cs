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
    /// Interaction logic for CatchGameView.xaml
    /// </summary>
    public partial class CatchGameView : UserControl
    {
        Random rand = new Random();
        int score = 0;
        int maxScore = 5;
        DispatcherTimer timer = new DispatcherTimer();
        BaseModel _model;
        string[] foodEmojis = { "🍎", "🍕", "🍔", "🍩", "🍪", "🍓", "🍇", "🥕" };

        public CatchGameView(BaseModel model)
        {
            InitializeComponent();

            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
            _model = model;
            Loaded += (s, e) => MoveFood();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            MoveFood();
        }

        private void MoveFood()
        {
            double maxX = Math.Max(0, PlayArea.ActualWidth - Food.ActualWidth);
            double maxY = Math.Max(0, PlayArea.ActualHeight - Food.ActualHeight);

            double x = rand.NextDouble() * maxX;
            double y = rand.NextDouble() * maxY;

            Canvas.SetLeft(Food, x);
            Canvas.SetTop(Food, y);

            Food.Text = foodEmojis[rand.Next(foodEmojis.Length)];
            Food.FontSize = rand.Next(30, 50);
        }

        private void Food_MouseDown(object sender, MouseButtonEventArgs e)
        {
            score++;
            ScoreText.Text = $"Food: {score}";

            if (score >= maxScore)
            {
                timer.Stop();

                _model.Happiness.Refresh();
                MessageBox.Show("Nice! You caught them all!");

                var mainWindow = Application.Current.Windows.OfType<Game>().FirstOrDefault();
                mainWindow?.SwitchGameUserControl(new GardenView(_model));
                return;
            }

            MoveFood();
        }
    }
}
