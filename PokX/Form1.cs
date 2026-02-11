using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PokX
{
    public partial class Form1 : Form
    {
       


        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //var folderPath = string.Empty;
            //using (var fbd = new FolderBrowserDialog())
            //{
            //    DialogResult result = fbd.ShowDialog();

            //    if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
            //    {
            //        folderPath = fbd.SelectedPath;
            //    }
            //}

            //if (!string.IsNullOrEmpty(folderPath))
            //{
                var screens = ComInterface.GetScreenOfTables();
   
            var cardTemplates = System.IO.Directory.GetFiles(@"C:\Users\Nicolas\Desktop\PokxTmp\template_cards");

            var cardFounds = new List<string>();


            foreach (var cardTemplate in cardTemplates)
            {
                foreach (var screen in screens)
                {
                    if (screen.Contains(new Bitmap(cardTemplate)))
                        cardFounds.Add(cardTemplate);
                       
                }
            }
            //}

            if (cardFounds.Any())
                MessageBox.Show("Found:" + String.Join(Environment.NewLine, cardFounds));
            else
            {
                MessageBox.Show("Nothind Found:");
            }


        }
    }

}

