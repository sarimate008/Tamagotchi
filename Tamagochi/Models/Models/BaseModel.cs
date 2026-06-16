using Models.Enums;
using Models.HelpClasses;
using System.ComponentModel;
using System.Net.Cache;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using Tamagochi.CharacterRepository;
using static System.Net.Mime.MediaTypeNames;
using System.Windows;

namespace Models.Models
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(RedCat), "RedCat")]
    [JsonDerivedType(typeof(GreyCat), "GreyCat")]
    [JsonDerivedType(typeof(WhiteCat), "WhiteCat")]
    public abstract class BaseModel : INotifyPropertyChanged
    {
        private SaveManager _saveManager = new SaveManager();
        public DateTime LastPlayed { get; set; } = DateTime.Now;
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; }
        public string ImagePath { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
        public event Action Died;

        public void Die()
        {
            Died?.Invoke();
        }

        public bool IsDead()
        {
            return AgeValue >= 15 || HungerValue <= 0 || ThirstValue <= 0 || SleepValue <= 0 || HappinessValue <= 0;
        }

        public void Update()
        {
            if (IsDead())
            {
                Die();
                return;
            }

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HungerValue)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ThirstValue)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SleepValue)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HappinessValue)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AgeValue)));
            //_saveManager.Update(this);  

        }

        public Need Hunger { get; set; } = new Need();
        public Need Thirst { get; set; } = new Need();
        public Need Sleep { get; set; } = new Need();
        public Need Happiness { get; set; } = new Need();
        public Age Age { get; set; } = new Age();

        public BaseModel(string name)
        {
            Name = name;
        }

        public BaseModel() { }

        public void Eat() => Hunger.Refresh();
        public void Drink() => Thirst.Refresh();
        public void SleepNow() => Sleep.Refresh();
        public void Play() => Happiness.Refresh();
        public double HungerValue => Hunger.GetValue();
        public double ThirstValue => Thirst.GetValue();
        public double SleepValue => Sleep.GetValue();
        public double HappinessValue => Happiness.GetValue();
        public double AgeValue => Age.GetValue();
    }
}

