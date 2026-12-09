namespace GestionCourses
{
    partial class Connexion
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
            this.Bt_Connexion = new System.Windows.Forms.Button();
            this.Utilisateur = new System.Windows.Forms.Label();
            this.ch_Utilisateur = new System.Windows.Forms.TextBox();
            this.MotDePasse = new System.Windows.Forms.Label();
            this.ch_mdp = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Bt_Connexion
            // 
            this.Bt_Connexion.Location = new System.Drawing.Point(333, 288);
            this.Bt_Connexion.Name = "Bt_Connexion";
            this.Bt_Connexion.Size = new System.Drawing.Size(75, 23);
            this.Bt_Connexion.TabIndex = 0;
            this.Bt_Connexion.Text = "Connexion";
            this.Bt_Connexion.UseVisualStyleBackColor = true;
            this.Bt_Connexion.Click += new System.EventHandler(this.Bt_Connexion_Click);
            // 
            // Utilisateur
            // 
            this.Utilisateur.AutoSize = true;
            this.Utilisateur.Location = new System.Drawing.Point(245, 142);
            this.Utilisateur.Name = "Utilisateur";
            this.Utilisateur.Size = new System.Drawing.Size(53, 13);
            this.Utilisateur.TabIndex = 1;
            this.Utilisateur.Text = "Utilisateur";
            // 
            // ch_Utilisateur
            // 
            this.ch_Utilisateur.Location = new System.Drawing.Point(333, 142);
            this.ch_Utilisateur.Name = "ch_Utilisateur";
            this.ch_Utilisateur.Size = new System.Drawing.Size(100, 20);
            this.ch_Utilisateur.TabIndex = 2;
            // 
            // MotDePasse
            // 
            this.MotDePasse.AutoSize = true;
            this.MotDePasse.Location = new System.Drawing.Point(245, 193);
            this.MotDePasse.Name = "MotDePasse";
            this.MotDePasse.Size = new System.Drawing.Size(71, 13);
            this.MotDePasse.TabIndex = 4;
            this.MotDePasse.Text = "Mot de passe";
            this.MotDePasse.Click += new System.EventHandler(this.label2_Click);
            // 
            // ch_mdp
            // 
            this.ch_mdp.Location = new System.Drawing.Point(333, 193);
            this.ch_mdp.Name = "ch_mdp";
            this.ch_mdp.Size = new System.Drawing.Size(100, 20);
            this.ch_mdp.TabIndex = 5;
            this.ch_mdp.UseSystemPasswordChar = true;
            // 
            // Connexion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ch_mdp);
            this.Controls.Add(this.MotDePasse);
            this.Controls.Add(this.ch_Utilisateur);
            this.Controls.Add(this.Utilisateur);
            this.Controls.Add(this.Bt_Connexion);
            this.Name = "Connexion";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Bt_Connexion;
        private System.Windows.Forms.Label Utilisateur;
        private System.Windows.Forms.TextBox ch_Utilisateur;
        private System.Windows.Forms.Label MotDePasse;
        private System.Windows.Forms.TextBox ch_mdp;
    }
}

