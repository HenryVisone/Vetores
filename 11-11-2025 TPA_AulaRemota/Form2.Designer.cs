namespace _11_11_2025_TPA_AulaRemota
{
    partial class frmqdn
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
            this.lbln1 = new System.Windows.Forms.Label();
            this.lblresult = new System.Windows.Forms.Label();
            this.txtn1 = new System.Windows.Forms.TextBox();
            this.txtresulta = new System.Windows.Forms.TextBox();
            this.btninserir = new System.Windows.Forms.Button();
            this.bntapresentar = new System.Windows.Forms.Button();
            this.btnapagar = new System.Windows.Forms.Button();
            this.btnvoltar = new System.Windows.Forms.Button();
            this.txtresultb = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lbln1
            // 
            this.lbln1.AutoSize = true;
            this.lbln1.Location = new System.Drawing.Point(464, 263);
            this.lbln1.Name = "lbln1";
            this.lbln1.Size = new System.Drawing.Size(177, 25);
            this.lbln1.TabIndex = 0;
            this.lbln1.Text = "Insira um número";
            // 
            // lblresult
            // 
            this.lblresult.AutoSize = true;
            this.lblresult.Location = new System.Drawing.Point(464, 442);
            this.lblresult.Name = "lblresult";
            this.lblresult.Size = new System.Drawing.Size(126, 25);
            this.lblresult.TabIndex = 2;
            this.lblresult.Text = "Resultados:";
            // 
            // txtn1
            // 
            this.txtn1.Location = new System.Drawing.Point(917, 263);
            this.txtn1.Name = "txtn1";
            this.txtn1.Size = new System.Drawing.Size(100, 31);
            this.txtn1.TabIndex = 3;
            // 
            // txtresulta
            // 
            this.txtresulta.Enabled = false;
            this.txtresulta.Location = new System.Drawing.Point(734, 442);
            this.txtresulta.Multiline = true;
            this.txtresulta.Name = "txtresulta";
            this.txtresulta.ReadOnly = true;
            this.txtresulta.Size = new System.Drawing.Size(160, 385);
            this.txtresulta.TabIndex = 5;
            // 
            // btninserir
            // 
            this.btninserir.Location = new System.Drawing.Point(421, 888);
            this.btninserir.Name = "btninserir";
            this.btninserir.Size = new System.Drawing.Size(150, 70);
            this.btninserir.TabIndex = 6;
            this.btninserir.Text = "Inserir";
            this.btninserir.UseVisualStyleBackColor = true;
            this.btninserir.Click += new System.EventHandler(this.btninserir_Click);
            // 
            // bntapresentar
            // 
            this.bntapresentar.Location = new System.Drawing.Point(722, 888);
            this.bntapresentar.Name = "bntapresentar";
            this.bntapresentar.Size = new System.Drawing.Size(150, 70);
            this.bntapresentar.TabIndex = 7;
            this.bntapresentar.Text = "Apresentar";
            this.bntapresentar.UseVisualStyleBackColor = true;
            this.bntapresentar.Click += new System.EventHandler(this.bntapresentar_Click);
            // 
            // btnapagar
            // 
            this.btnapagar.Location = new System.Drawing.Point(1040, 888);
            this.btnapagar.Name = "btnapagar";
            this.btnapagar.Size = new System.Drawing.Size(150, 70);
            this.btnapagar.TabIndex = 8;
            this.btnapagar.Text = "Apagar";
            this.btnapagar.UseVisualStyleBackColor = true;
            this.btnapagar.Click += new System.EventHandler(this.btnapagar_Click);
            // 
            // btnvoltar
            // 
            this.btnvoltar.Location = new System.Drawing.Point(1383, 888);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(150, 70);
            this.btnvoltar.TabIndex = 9;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = true;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // txtresultb
            // 
            this.txtresultb.Enabled = false;
            this.txtresultb.Location = new System.Drawing.Point(1012, 442);
            this.txtresultb.Multiline = true;
            this.txtresultb.Name = "txtresultb";
            this.txtresultb.ReadOnly = true;
            this.txtresultb.Size = new System.Drawing.Size(178, 385);
            this.txtresultb.TabIndex = 10;
            // 
            // frmqdn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1984, 1219);
            this.Controls.Add(this.txtresultb);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.btnapagar);
            this.Controls.Add(this.bntapresentar);
            this.Controls.Add(this.btninserir);
            this.Controls.Add(this.txtresulta);
            this.Controls.Add(this.txtn1);
            this.Controls.Add(this.lblresult);
            this.Controls.Add(this.lbln1);
            this.Name = "frmqdn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quadrado do N°";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbln1;
        private System.Windows.Forms.Label lblresult;
        private System.Windows.Forms.TextBox txtn1;
        private System.Windows.Forms.TextBox txtresulta;
        private System.Windows.Forms.Button btninserir;
        private System.Windows.Forms.Button bntapresentar;
        private System.Windows.Forms.Button btnapagar;
        private System.Windows.Forms.Button btnvoltar;
        private System.Windows.Forms.TextBox txtresultb;
    }
}