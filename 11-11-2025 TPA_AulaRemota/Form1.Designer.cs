namespace _11_11_2025_TPA_AulaRemota
{
    partial class frmmenu
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.programasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mstisair = new System.Windows.Forms.ToolStripMenuItem();
            this.mstiqdn = new System.Windows.Forms.ToolStripMenuItem();
            this.mstinn = new System.Windows.Forms.ToolStripMenuItem();
            this.msticdn = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.programasToolStripMenuItem,
            this.mstisair});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1917, 40);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // programasToolStripMenuItem
            // 
            this.programasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mstiqdn,
            this.mstinn,
            this.msticdn});
            this.programasToolStripMenuItem.Name = "programasToolStripMenuItem";
            this.programasToolStripMenuItem.Size = new System.Drawing.Size(146, 38);
            this.programasToolStripMenuItem.Text = "Programas";
            // 
            // mstisair
            // 
            this.mstisair.Name = "mstisair";
            this.mstisair.Size = new System.Drawing.Size(73, 38);
            this.mstisair.Text = "Sair";
            this.mstisair.Click += new System.EventHandler(this.mstisair_Click);
            // 
            // mstiqdn
            // 
            this.mstiqdn.Name = "mstiqdn";
            this.mstiqdn.Size = new System.Drawing.Size(359, 44);
            this.mstiqdn.Text = "Quadrado do N°";
            this.mstiqdn.Click += new System.EventHandler(this.mstiqdn_Click);
            // 
            // mstinn
            // 
            this.mstinn.Name = "mstinn";
            this.mstinn.Size = new System.Drawing.Size(359, 44);
            this.mstinn.Text = "N° Negativo";
            this.mstinn.Click += new System.EventHandler(this.mstinn_Click);
            // 
            // msticdn
            // 
            this.msticdn.Name = "msticdn";
            this.msticdn.Size = new System.Drawing.Size(359, 44);
            this.msticdn.Text = "Cubo do N°";
            this.msticdn.Click += new System.EventHandler(this.msticdn_Click);
            // 
            // frmmenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1917, 1069);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmmenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem programasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mstiqdn;
        private System.Windows.Forms.ToolStripMenuItem mstinn;
        private System.Windows.Forms.ToolStripMenuItem msticdn;
        private System.Windows.Forms.ToolStripMenuItem mstisair;
    }
}

