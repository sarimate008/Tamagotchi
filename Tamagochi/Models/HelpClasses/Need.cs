using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Tamagochi.CharacterRepository;


namespace Models.HelpClasses
{
    public class Need
    {
        private const int MaxValue = 10;
        public double multiplier = 1;

        public DateTime LastUpdate { get; set; }

        public Need()
        {
            LastUpdate = DateTime.Now;
        }

        public void Refresh()
        {
            if(this.GetValue() <= 8)
            {
                LastUpdate = DateTime.Now;
            }
        }

        //1p = 1 ertek -> majd kesobb 1ora = 1 ertek 
        public int GetValue()
        {
            var minutesPassed = (DateTime.Now - LastUpdate).TotalMinutes;
            double decrease = (int)Math.Floor(minutesPassed) * multiplier;
            return Math.Max(0, (int)Math.Floor(MaxValue - decrease));
        }
    }
}
