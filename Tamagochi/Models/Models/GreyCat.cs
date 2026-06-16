using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Models
{
    public class GreyCat : BaseModel
    {
        public GreyCat(string name) : base(name)
        {
            ImagePath = "/Assets/cat_szurke.png";
            Thirst.multiplier = 2;
        }
    }
}
