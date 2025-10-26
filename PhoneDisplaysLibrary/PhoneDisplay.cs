using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneDisplaysLibrary
{
    // Абстрактний продукт
    public abstract class PhoneDisplay
    {
        public abstract string ShowLogo();
        public abstract string ShowIcons();
        public abstract string LoadHomeScreen();
    }
}
