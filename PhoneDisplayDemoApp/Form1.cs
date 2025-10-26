using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PhoneDisplaysLibrary;

namespace PhoneDisplayDemoApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnApple_Click(object sender, EventArgs e)
        {
            DisplayFactory factory = new AppleFactory();
            ShowDisplay(factory, "apple.png");
        }

        private void btnSamsung_Click(object sender, EventArgs e)
        {
            DisplayFactory factory = new SamsungFactory();
            ShowDisplay(factory, "samsung.png");
        }

        private void btnXiaomi_Click(object sender, EventArgs e)
        {
            DisplayFactory factory = new XiaomiFactory();
            ShowDisplay(factory, "xiaomi.png");
        }
        private void ShowDisplay(DisplayFactory factory, string logoFileName)
        {
            PhoneDisplay display = factory.CreateDisplay();

            // Завантажити картинку з теки виконуваного файлу
            string exeFolder = AppDomain.CurrentDomain.BaseDirectory;
            string imgPath = Path.Combine(exeFolder, logoFileName);
            if (File.Exists(imgPath))
                pictureBoxLogo.Image = Image.FromFile(imgPath);
            else
                pictureBoxLogo.Image = null;

            textBoxInfo.Clear();
            textBoxInfo.AppendText(display.ShowLogo() + Environment.NewLine);
            textBoxInfo.AppendText(display.ShowIcons() + Environment.NewLine);
            textBoxInfo.AppendText(display.LoadHomeScreen() + Environment.NewLine);
        }

    }
}
