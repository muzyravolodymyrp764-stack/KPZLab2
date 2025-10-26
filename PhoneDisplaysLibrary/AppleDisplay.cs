using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneDisplaysLibrary
{
    public class AppleDisplay : PhoneDisplay
    {
        public override string ShowLogo() => "Apple logo shown";
        public override string ShowIcons() => "Icons: Safari, Messages, App Store";
        public override string LoadHomeScreen() => "Home screen loaded: iOS layout";
    }
}
