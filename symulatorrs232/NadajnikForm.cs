using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SymulatorRS232
{
    public partial class NadajnikForm : Form
    {

        private bool[][] lancuch;
        OdbiornikForm odbiornik = new OdbiornikForm();


        public NadajnikForm()
        {
            InitializeComponent();
            
            odbiornik.Show();
        }

        private void KonwertujButton_Click(object sender, EventArgs e)
        {
            lancuch = ObslugaTekstu.LancuchNaSlowaBinarne(WprowadzonyTextBox.Text); 
            ZakodowanyTextBox.Text = ObslugaTekstu.CyfraNaTekst(lancuch);
        }

        private void WyslijButton_Click(object sender, EventArgs e)
        {
            odbiornik.lancuch = lancuch;
            odbiornik.OdebranyTextBox.Text = ObslugaTekstu.CyfraNaTekst(odbiornik.lancuch);
        }

        private void WprowadzonyTextBox_TextChanged(object sender, EventArgs e)
        {
            if(WprowadzonyTextBox.Text.Equals("")) KonwertujButton.Enabled = false;
            else KonwertujButton.Enabled = true;
        }

        private void ZakodowanyTextBox_TextChanged(object sender, EventArgs e)
        {
            if (ZakodowanyTextBox.Text.Equals("")) WyslijButton.Enabled = false;
            else WyslijButton.Enabled = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
