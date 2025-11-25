namespace _11_11_2025_TPA_AulaRemota
{
    partial class frmcdn
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtinserir = new System.Windows.Forms.TextBox();
            this.txtnum = new System.Windows.Forms.TextBox();
            this.txte3 = new System.Windows.Forms.TextBox();
            this.lblinserir = new System.Windows.Forms.Label();
            this.txtpesquisa = new System.Windows.Forms.TextBox();
            this.btncalcular = new System.Windows.Forms.Button();
            this.btnapagar = new System.Windows.Forms.Button();
            this.btninserir = new System.Windows.Forms.Button();
            this.btnvoltar = new System.Windows.Forms.Button();
            this.lblr = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtinserir
            // 
            this.txtinserir.Location = new System.Drawing.Point(899, 200);
            this.txtinserir.Name = "txtinserir";
            this.txtinserir.Size = new System.Drawing.Size(133, 31);
            this.txtinserir.TabIndex = 0;
            // 
            // txtnum
            // 
            this.txtnum.Location = new System.Drawing.Point(801, 326);
            this.txtnum.Multiline = true;
            this.txtnum.Name = "txtnum";
            this.txtnum.ReadOnly = true;
            this.txtnum.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtnum.Size = new System.Drawing.Size(130, 350);
            this.txtnum.TabIndex = 1;
            // 
            // txte3
            // 
            this.txte3.Location = new System.Drawing.Point(985, 326);
            this.txte3.Multiline = true;
            this.txte3.Name = "txte3";
            this.txte3.ReadOnly = true;
            this.txte3.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txte3.Size = new System.Drawing.Size(207, 350);
            this.txte3.TabIndex = 2;
            // 
            // lblinserir
            // 
            this.lblinserir.AutoSize = true;
            this.lblinserir.Location = new System.Drawing.Point(570, 206);
            this.lblinserir.Name = "lblinserir";
            this.lblinserir.Size = new System.Drawing.Size(177, 25);
            this.lblinserir.TabIndex = 3;
            this.lblinserir.Text = "Insira um número";
            // 
            // txtpesquisa
            // 
            this.txtpesquisa.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.txtpesquisa.Location = new System.Drawing.Point(841, 705);
            this.txtpesquisa.Name = "txtpesquisa";
            this.txtpesquisa.Size = new System.Drawing.Size(282, 31);
            this.txtpesquisa.TabIndex = 4;
            this.txtpesquisa.Text = "Procurar na segunda coluna";
            this.txtpesquisa.TextChanged += new System.EventHandler(this.txtpesquisa_TextChanged);
            // 
            // btncalcular
            // 
            this.btncalcular.Location = new System.Drawing.Point(741, 888);
            this.btncalcular.Name = "btncalcular";
            this.btncalcular.Size = new System.Drawing.Size(150, 70);
            this.btncalcular.TabIndex = 5;
            this.btncalcular.Text = "Calcular";
            this.btncalcular.UseVisualStyleBackColor = true;
            this.btncalcular.Click += new System.EventHandler(this.btncalcular_Click);
            // 
            // btnapagar
            // 
            this.btnapagar.Location = new System.Drawing.Point(1042, 888);
            this.btnapagar.Name = "btnapagar";
            this.btnapagar.Size = new System.Drawing.Size(150, 70);
            this.btnapagar.TabIndex = 6;
            this.btnapagar.Text = "Apagar";
            this.btnapagar.UseVisualStyleBackColor = true;
            this.btnapagar.Click += new System.EventHandler(this.btnapagar_Click);
            // 
            // btninserir
            // 
            this.btninserir.Location = new System.Drawing.Point(438, 888);
            this.btninserir.Name = "btninserir";
            this.btninserir.Size = new System.Drawing.Size(150, 70);
            this.btninserir.TabIndex = 7;
            this.btninserir.Text = "Inserir";
            this.btninserir.UseVisualStyleBackColor = true;
            this.btninserir.Click += new System.EventHandler(this.btninserir_Click);
            // 
            // btnvoltar
            // 
            this.btnvoltar.Location = new System.Drawing.Point(1345, 888);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(150, 70);
            this.btnvoltar.TabIndex = 8;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = true;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // lblr
            // 
            this.lblr.AutoSize = true;
            this.lblr.Location = new System.Drawing.Point(570, 338);
            this.lblr.Name = "lblr";
            this.lblr.Size = new System.Drawing.Size(126, 25);
            this.lblr.TabIndex = 9;
            this.lblr.Text = "Resultados:";
            // 
            // frmcdn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1959, 1154);
            this.Controls.Add(this.lblr);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.btninserir);
            this.Controls.Add(this.btnapagar);
            this.Controls.Add(this.btncalcular);
            this.Controls.Add(this.txtpesquisa);
            this.Controls.Add(this.lblinserir);
            this.Controls.Add(this.txte3);
            this.Controls.Add(this.txtnum);
            this.Controls.Add(this.txtinserir);
            this.Name = "frmcdn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cubo do N°";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtinserir;
        private System.Windows.Forms.TextBox txtnum;
        private System.Windows.Forms.TextBox txte3;
        private System.Windows.Forms.Label lblinserir;
        private System.Windows.Forms.TextBox txtpesquisa;
        private System.Windows.Forms.Button btncalcular;
        private System.Windows.Forms.Button btnapagar;
        private System.Windows.Forms.Button btninserir;
        private System.Windows.Forms.Button btnvoltar;
        private System.Windows.Forms.Label lblr;
    }
}