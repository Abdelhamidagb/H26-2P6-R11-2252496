namespace BonjourToutLeMonde
{
    partial class BonjourApp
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
            this.textEntre = new System.Windows.Forms.Label();
            this.lblNom = new System.Windows.Forms.Label();
            this.lblPrenom = new System.Windows.Forms.Label();
            this.textNom = new System.Windows.Forms.TextBox();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btnBonjour = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textEntre
            // 
            this.textEntre.AutoSize = true;
            this.textEntre.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEntre.Location = new System.Drawing.Point(63, 9);
            this.textEntre.Name = "textEntre";
            this.textEntre.Size = new System.Drawing.Size(459, 13);
            this.textEntre.TabIndex = 0;
            this.textEntre.Text = "Veuillez entrer les informations demandés, puis cliqueé sur le bounton \"Bonjour!";
            this.textEntre.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(66, 50);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(29, 13);
            this.lblNom.TabIndex = 1;
            this.lblNom.Text = "Nom\r\n";
            // 
            // lblPrenom
            // 
            this.lblPrenom.AutoSize = true;
            this.lblPrenom.Location = new System.Drawing.Point(66, 79);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.Size = new System.Drawing.Size(43, 13);
            this.lblPrenom.TabIndex = 2;
            this.lblPrenom.Text = "Prenom";
            // 
            // textNom
            // 
            this.textNom.Location = new System.Drawing.Point(116, 43);
            this.textNom.Name = "textNom";
            this.textNom.Size = new System.Drawing.Size(358, 20);
            this.textNom.TabIndex = 3;
            this.textNom.TextChanged += new System.EventHandler(this.textNom_TextChanged);
            // 
            // txtPrenom
            // 
            this.txtPrenom.Location = new System.Drawing.Point(116, 76);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.Size = new System.Drawing.Size(358, 20);
            this.txtPrenom.TabIndex = 4;
            this.txtPrenom.TextChanged += new System.EventHandler(this.txtPrenom_TextChanged);
            // 
            // btnBonjour
            // 
            this.btnBonjour.Location = new System.Drawing.Point(169, 117);
            this.btnBonjour.Name = "btnBonjour";
            this.btnBonjour.Size = new System.Drawing.Size(219, 23);
            this.btnBonjour.TabIndex = 5;
            this.btnBonjour.Text = "Bonjour";
            this.btnBonjour.UseVisualStyleBackColor = true;
            this.btnBonjour.Click += new System.EventHandler(this.btnBonjour_Click);
            // 
            // BonjourApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBonjour);
            this.Controls.Add(this.txtPrenom);
            this.Controls.Add(this.textNom);
            this.Controls.Add(this.lblPrenom);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.textEntre);
            this.Name = "BonjourApp";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.BonjourApp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label textEntre;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.TextBox textNom;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btnBonjour;
    }
}