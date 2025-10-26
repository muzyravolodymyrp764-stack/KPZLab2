using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneDisplaysLibrary
{
    // Абстрактна фабрика
    public abstract class DisplayFactory
    {
        public abstract PhoneDisplay CreateDisplay();
    }
}
