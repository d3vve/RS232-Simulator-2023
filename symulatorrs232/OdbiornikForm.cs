using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SymulatorRS232
{
    public partial class OdbiornikForm : Form
    {
        public bool[][] lancuch;
        public string[] zakazaneSlowa;

        public OdbiornikForm()
        {
            InitializeComponent();
        }

        private void OdbiornikForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void KonwertujButton_Click(object sender, EventArgs e)
        {
            string tekst = ObslugaTekstu.SlowaBinarneNaLancuch(lancuch);


            if (CenzuraCheckBox.Checked) tekst = ObslugaTekstu.Cenzura(tekst, zakazaneSlowa);
            
                OdkodowanyTextBox.Text = tekst;
        }

        private void OdebranyTextBox_TextChanged(object sender, EventArgs e)
        {
            if (OdebranyTextBox.Text.Equals(""))
            {
                OdszyfrujButton.Enabled = false;
                CenzuraCheckBox.Enabled = false;
            }
            else
            {
                OdszyfrujButton.Enabled = true;
                CenzuraCheckBox.Enabled = true;
            }


        }

        private void OdkodowanyTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void CenzuraCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (CenzuraCheckBox.Checked)
            {
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {

                    StreamReader f1 = new StreamReader(openFileDialog1.FileName);
                    int liczbaLinii = ObslugaTekstu.ZliczLinie(f1);
                    f1.Close();

                    //drugi streamreader do pobierania od nowa
                    StreamReader f2 = new StreamReader(openFileDialog1.FileName);
                    zakazaneSlowa = ObslugaTekstu.ZaladowaniePlikuDoTablicy(f2, liczbaLinii);
                    f2.Close();
                }
            }
        }
    }
}
