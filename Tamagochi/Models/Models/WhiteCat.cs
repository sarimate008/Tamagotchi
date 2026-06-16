using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Models
{
    public class WhiteCat : BaseModel
    {
        public WhiteCat(string name) : base(name)
        {
            ImagePath = "/Assets/cat_feher.png";
            Sleep.multiplier = 2;
            Energy = 100;
        }

        public int Energy { get; set; }
    }
}
