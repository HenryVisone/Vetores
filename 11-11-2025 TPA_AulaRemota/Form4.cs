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
    public partial class frmcdn : Form
    {
        public frmcdn()
        {
            InitializeComponent();
        }
        int i = 0, n;
        int[] a = new int[30];
        int[] b = new int[30];
        private void btnvoltar_Click(object sender, EventArgs e)
        {
            frmmenu menu = new frmmenu();
            Hide();
            menu.Show();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            txte3.Clear();
            for (i = 0; i <= 29; i++)
            {
                txte3.Text += b[i].ToString() + Environment.NewLine;
            }
        }

        private void txtpesquisa_TextChanged(object sender, EventArgs e)
        {
            string pesquisa = txtpesquisa.Text;
            txte3.Clear();
            for (i = 0; i < 30; i++)
            {
                if (b[i].ToString().Contains(pesquisa))
                {
                    txte3.Text += b[i].ToString() + Environment.NewLine;
                }
            }
        }

        private void btnapagar_Click(object sender, EventArgs e)
        {
            txtpesquisa.Clear();
            txtnum.Clear();
            txtinserir.Clear();
            Array.Clear(a, 0, a.Length);
            Array.Clear(b, 0, b.Length);
            txte3.Clear();
            i = 0;
            btninserir.Enabled = true;
            txtinserir.Enabled = true;
            txtinserir.Focus();
        }

        private void btninserir_Click(object sender, EventArgs e)
        {
            if (i > 29)
            {
                MessageBox.Show("Apague depois de Calcular!");
                btnapagar.Focus();
                return;
            }
            n = Convert.ToInt32(txtinserir.Text);
            a[i] = n;
            b[i] = n * n * n;
            txtnum.Text += a[i].ToString() + Environment.NewLine;
            i++;
            txtinserir.Clear();
            txtinserir.Focus();
            if (i > 29)
            {
                btninserir.Enabled = false;
                txtinserir.Enabled = false;
                btncalcular.Focus();
            }
        }
    }
}
