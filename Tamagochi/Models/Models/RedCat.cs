using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Models
{
    public class RedCat : BaseModel
    {
        public RedCat(string name) : base(name)
        {
            ImagePath = "/Assets/cat_narancs.png";
            Happiness.multiplier = 2;
        }
    }
}
