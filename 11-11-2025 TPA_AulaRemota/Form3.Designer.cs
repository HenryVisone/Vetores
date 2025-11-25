namespace _11_11_2025_TPA_AulaRemota
{
    partial class frmnn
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
            this.btninserir = new System.Windows.Forms.Button();
            this.btnapresentar = new System.Windows.Forms.Button();
            this.btnapagar = new System.Windows.Forms.Button();
            this.btnvoltar = new System.Windows.Forms.Button();
            this.lblnp = new System.Windows.Forms.Label();
            this.lblresultado = new System.Windows.Forms.Label();
            this.txtnp = new System.Windows.Forms.TextBox();
            this.txtpositivo = new System.Windows.Forms.TextBox();
            this.txtnegativo = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btninserir
            // 
            this.btninserir.Location = new System.Drawing.Point(456, 888);
            this.btninserir.Name = "btninserir";
            this.btninserir.Size = new System.Drawing.Size(150, 70);
            this.btninserir.TabIndex = 0;
            this.btninserir.Text = "Inserir";
            this.btninserir.UseVisualStyleBackColor = true;
            this.btninserir.Click += new System.EventHandler(this.btninserir_Click);
            // 
            // btnapresentar
            // 
            this.btnapresentar.Location = new System.Drawing.Point(742, 888);
            this.btnapresentar.Name = "btnapresentar";
            this.btnapresentar.Size = new System.Drawing.Size(150, 70);
            this.btnapresentar.TabIndex = 1;
            this.btnapresentar.Text = "Apresentar";
            this.btnapresentar.UseVisualStyleBackColor = true;
            this.btnapresentar.Click += new System.EventHandler(this.btnapresentar_Click);
            // 
            // btnapagar
            // 
            this.btnapagar.Location = new System.Drawing.Point(1031, 888);
            this.btnapagar.Name = "btnapagar";
            this.btnapagar.Size = new System.Drawing.Size(150, 70);
            this.btnapagar.TabIndex = 2;
            this.btnapagar.Text = "Apagar";
            this.btnapagar.UseVisualStyleBackColor = true;
            this.btnapagar.Click += new System.EventHandler(this.btnapagar_Click);
            // 
            // btnvoltar
            // 
            this.btnvoltar.Location = new System.Drawing.Point(1327, 888);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(150, 70);
            this.btnvoltar.TabIndex = 3;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = true;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // lblnp
            // 
            this.lblnp.AutoSize = true;
            this.lblnp.Location = new System.Drawing.Point(509, 238);
            this.lblnp.Name = "lblnp";
            this.lblnp.Size = new System.Drawing.Size(177, 25);
            this.lblnp.TabIndex = 4;
            this.lblnp.Text = "Insira um número";
            // 
            // lblresultado
            // 
            this.lblresultado.AutoSize = true;
            this.lblresultado.Location = new System.Drawing.Point(509, 395);
            this.lblresultado.Name = "lblresultado";
            this.lblresultado.Size = new System.Drawing.Size(126, 25);
            this.lblresultado.TabIndex = 5;
            this.lblresultado.Text = "Resultados:";
            // 
            // txtnp
            // 
            this.txtnp.Location = new System.Drawing.Point(894, 238);
            this.txtnp.Name = "txtnp";
            this.txtnp.Size = new System.Drawing.Size(148, 31);
            this.txtnp.TabIndex = 6;
            // 
            // txtpositivo
            // 
            this.txtpositivo.Enabled = false;
            this.txtpositivo.Location = new System.Drawing.Point(775, 395);
            this.txtpositivo.Multiline = true;
            this.txtpositivo.Name = "txtpositivo";
            this.txtpositivo.Size = new System.Drawing.Size(150, 343);
            this.txtpositivo.TabIndex = 7;
            // 
            // txtnegativo
            // 
            this.txtnegativo.Enabled = false;
            this.txtnegativo.Location = new System.Drawing.Point(1020, 393);
            this.txtnegativo.Multiline = true;
            this.txtnegativo.Name = "txtnegativo";
            this.txtnegativo.Size = new System.Drawing.Size(150, 345);
            this.txtnegativo.TabIndex = 8;
            // 
            // frmnn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1958, 1173);
            this.Controls.Add(this.txtnegativo);
            this.Controls.Add(this.txtpositivo);
            this.Controls.Add(this.txtnp);
            this.Controls.Add(this.lblresultado);
            this.Controls.Add(this.lblnp);
            this.Controls.Add(this.btnvoltar);
            this.Controls.Add(this.btnapagar);
            this.Controls.Add(this.btnapresentar);
            this.Controls.Add(this.btninserir);
            this.Name = "frmnn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "N° Negativo";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btninserir;
        private System.Windows.Forms.Button btnapresentar;
        private System.Windows.Forms.Button btnapagar;
        private System.Windows.Forms.Button btnvoltar;
        private System.Windows.Forms.Label lblnp;
        private System.Windows.Forms.Label lblresultado;
        private System.Windows.Forms.TextBox txtnp;
        private System.Windows.Forms.TextBox txtpositivo;
        private System.Windows.Forms.TextBox txtnegativo;
    }
}