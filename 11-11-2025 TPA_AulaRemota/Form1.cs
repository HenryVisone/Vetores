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
    public partial class frmmenu : Form
    {
        public frmmenu()
        {
            InitializeComponent();
        }

        private void mstisair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mstiqdn_Click(object sender, EventArgs e)
        {
            frmqdn qdn = new frmqdn();
            Hide();
            qdn.Show();
        }

        private void mstinn_Click(object sender, EventArgs e)
        {
            frmnn nn = new frmnn();
            Hide();
            nn.Show();
        }

        private void msticdn_Click(object sender, EventArgs e)
        {
            frmcdn cdn = new frmcdn();
            Hide();
            cdn.Show();
        }
    }
}
