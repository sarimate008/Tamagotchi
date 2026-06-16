using Models.Models;
using System.Configuration;
using System.Data;
using System.Windows;
using Tamagochi.CharacterRepository;

namespace Tamagochi
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public BaseModel? CurrentCharacter { get; set; }

        protected override void OnExit(ExitEventArgs e)
        {
            if (CurrentCharacter != null)
            {
                var saveManager = new SaveManager();
                saveManager.Save(CurrentCharacter);
            }

            base.OnExit(e);
        }
    }

}
