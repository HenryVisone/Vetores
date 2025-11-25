using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _11_11_2025_TPA_AulaRemota
{
    public partial class frmqdn : Form
    {
        public frmqdn()
        {
            InitializeComponent();
        }
        int i=0, n;
        int[] a = new int[15];
        int[] b = new int[15];

        private void bntapresentar_Click(object sender, EventArgs e)
        {
            for (i = 0; i <= 14; i++)
            {
                txtresulta.Text +=  a[i].ToString() + Environment.NewLine;
                txtresultb.Text +=  b[i].ToString() + Environment.NewLine;
            }
        }

        private void btnapagar_Click(object sender, EventArgs e)
        {
            txtn1.Clear();
            txtresulta.Clear();
            txtresultb.Clear();
            Array.Clear(a, 0, a.Length);
            Array.Clear(b, 0, b.Length);
            btninserir.Enabled = true;
            i = 0;
            txtn1.Enabled = true;
            txtn1.Focus();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            frmmenu menu = new frmmenu();
            Hide();
            menu.Show();
        }

        private void btninserir_Click(object sender, EventArgs e)
        {
            if (i > 14)
            {
                MessageBox.Show("Apague depois de Apresentar!");
                btnapagar.Focus();
                return;
            }
            n = Convert.ToInt32(txtn1.Text);
            a[i] = n;
            b[i] = n * n;
            i++;
            txtn1.Clear();
            txtn1.Focus();
            if (i > 14)
            {
                btninserir.Enabled = false;
                txtn1.Enabled = false;
                bntapresentar.Focus();
            }
        }
    }
}
