using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneDisplaysLibrary
{
    public class SamsungFactory : DisplayFactory
    {
        public override PhoneDisplay CreateDisplay() => new SamsungDisplay();
    }
}
