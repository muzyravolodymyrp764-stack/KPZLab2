using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneDisplaysLibrary
{
    public class XiaomiDisplay : PhoneDisplay
    {
        public override string ShowLogo() => "Xiaomi logo shown";
        public override string ShowIcons() => "Icons: Mi Store, Themes, Cleaner";
        public override string LoadHomeScreen() => "Home screen loaded: MIUI layout";
    }
}
