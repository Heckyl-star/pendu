namespace Page1
{
    partial class Page1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.LblJeuPendu = new System.Windows.Forms.Label();
            this.BtnCliquez = new System.Windows.Forms.Button();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // LblJeuPendu
            // 
            this.LblJeuPendu.AutoSize = true;
            this.LblJeuPendu.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblJeuPendu.Location = new System.Drawing.Point(313, 33);
            this.LblJeuPendu.Name = "LblJeuPendu";
            this.LblJeuPendu.Size = new System.Drawing.Size(156, 24);
            this.LblJeuPendu.TabIndex = 0;
            this.LblJeuPendu.Text = "JEU DU PENDU !";
            // 
            // BtnCliquez
            // 
            this.BtnCliquez.BackColor = System.Drawing.Color.Red;
            this.BtnCliquez.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCliquez.ForeColor = System.Drawing.SystemColors.ControlText;
            this.BtnCliquez.Location = new System.Drawing.Point(317, 157);
            this.BtnCliquez.Name = "BtnCliquez";
            this.BtnCliquez.Size = new System.Drawing.Size(152, 48);
            this.BtnCliquez.TabIndex = 1;
            this.BtnCliquez.Text = "Cliquez pour jouer !";
            this.BtnCliquez.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Page1.Properties.Resources.Screenshot_2025_11_26_at_12_18_16_jeu_du_pendu___Recherche_Google;
            this.pictureBox1.Location = new System.Drawing.Point(240, 280);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(339, 114);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // Page1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.BtnCliquez);
            this.Controls.Add(this.LblJeuPendu);
            this.Name = "Page1";
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblJeuPendu;
        private System.Windows.Forms.Button BtnCliquez;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

