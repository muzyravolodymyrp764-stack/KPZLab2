using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneDisplaysLibrary
{
    public class XiaomiFactory : DisplayFactory
    {
        public override PhoneDisplay CreateDisplay() => new XiaomiDisplay();
    }
}
