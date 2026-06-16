using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.HelpClasses
{
    public class Age
    {
        private const int MaxValue = 15;

        public DateTime LastUpdate { get; set; }

        public Age()
        {
            LastUpdate = DateTime.Now;
        }

        // 1 óra = +1 érték (0 → 10)
        public int GetValue()
        {
            var minutesPassed = (DateTime.Now - LastUpdate).TotalMinutes;
            int increase = (int)Math.Floor(minutesPassed);

            return Math.Min(MaxValue, increase);
        }
    }
}
