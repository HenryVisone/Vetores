using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _11_11_2025_TPA_AulaRemota
{
    public partial class frmnn : Form
    {
        public frmnn()
        {
            InitializeComponent();
        }
        int i = 0, n;
        int[] a = new int[10];
        int[] b = new int[10];

        private void btnapresentar_Click(object sender, EventArgs e)
        {
            for (i = 0; i <= 9; i++)
            {
                txtpositivo.Text += a[i].ToString() + Environment.NewLine;
                txtnegativo.Text += b[i].ToString() + Environment.NewLine;
            }
        }

        private void btnapagar_Click(object sender, EventArgs e)
        {
            txtnp.Clear();
            txtpositivo.Clear();
            txtnegativo.Clear();
            Array.Clear(a, 0, a.Length);
            Array.Clear(b, 0, b.Length);
            btninserir.Enabled = true;
            i = 0;
            txtnp.Enabled = true;
            txtnp.Focus();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            frmmenu menu = new frmmenu();
            Hide();
            menu.Show();
        }

        private void btninserir_Click(object sender, EventArgs e)
        {
            if (i > 9)
            {
                MessageBox.Show("Apague depois de Apresentar!");
                btnapagar.Focus();
                return;
            }
            n = Convert.ToInt32(txtnp.Text);
            a[i] = n;
            b[i] = n * -1;
            i++;
            txtnp.Clear();
            txtnp.Focus();
            if (i > 9)
            {
                btninserir.Enabled = false;
                txtnp.Enabled = false;
                btnapresentar.Focus();
            }
            
        }
    }
}
