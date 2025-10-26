using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneDisplaysLibrary
{
    public class SamsungDisplay : PhoneDisplay
    {
        public override string ShowLogo() => "Samsung logo shown";
        public override string ShowIcons() => "Icons: Galaxy Store, Camera, Messages";
        public override string LoadHomeScreen() => "Home screen loaded: OneUI layout";
    }
}