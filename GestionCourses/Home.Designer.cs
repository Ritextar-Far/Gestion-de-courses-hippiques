namespace GestionCourses
{
    partial class Home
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
            this.Administation_entraîneurs = new System.Windows.Forms.Button();
            this.Administation_jockeys = new System.Windows.Forms.Button();
            this.Administation_courses = new System.Windows.Forms.Button();
            this.Gestion_courses = new System.Windows.Forms.Button();
            this.Gestion_résultats = new System.Windows.Forms.Button();
            this.Administation_chevaux = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Administation_entraîneurs
            // 
            this.Administation_entraîneurs.Location = new System.Drawing.Point(334, 100);
            this.Administation_entraîneurs.Name = "Administation_entraîneurs";
            this.Administation_entraîneurs.Size = new System.Drawing.Size(111, 65);
            this.Administation_entraîneurs.TabIndex = 1;
            this.Administation_entraîneurs.Text = "Administation des entraîneurs";
            this.Administation_entraîneurs.UseVisualStyleBackColor = true;
            // 
            // Administation_jockeys
            // 
            this.Administation_jockeys.Location = new System.Drawing.Point(572, 100);
            this.Administation_jockeys.Name = "Administation_jockeys";
            this.Administation_jockeys.Size = new System.Drawing.Size(111, 65);
            this.Administation_jockeys.TabIndex = 2;
            this.Administation_jockeys.Text = "Administation des jockeys et propriétaires";
            this.Administation_jockeys.UseVisualStyleBackColor = true;
            // 
            // Administation_courses
            // 
            this.Administation_courses.Location = new System.Drawing.Point(106, 247);
            this.Administation_courses.Name = "Administation_courses";
            this.Administation_courses.Size = new System.Drawing.Size(111, 65);
            this.Administation_courses.TabIndex = 3;
            this.Administation_courses.Text = "Administation des courses";
            this.Administation_courses.UseVisualStyleBackColor = true;
            // 
            // Gestion_courses
            // 
            this.Gestion_courses.Location = new System.Drawing.Point(334, 247);
            this.Gestion_courses.Name = "Gestion_courses";
            this.Gestion_courses.Size = new System.Drawing.Size(111, 65);
            this.Gestion_courses.TabIndex = 4;
            this.Gestion_courses.Text = "Gestion des courses";
            this.Gestion_courses.UseVisualStyleBackColor = true;
            // 
            // Gestion_résultats
            // 
            this.Gestion_résultats.Location = new System.Drawing.Point(572, 247);
            this.Gestion_résultats.Name = "Gestion_résultats";
            this.Gestion_résultats.Size = new System.Drawing.Size(111, 65);
            this.Gestion_résultats.TabIndex = 5;
            this.Gestion_résultats.Text = "Gestion des résultats";
            this.Gestion_résultats.UseVisualStyleBackColor = true;
            // 
            // Administation_chevaux
            // 
            this.Administation_chevaux.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.Administation_chevaux.Location = new System.Drawing.Point(106, 100);
            this.Administation_chevaux.Name = "Administation_chevaux";
            this.Administation_chevaux.Size = new System.Drawing.Size(111, 65);
            this.Administation_chevaux.TabIndex = 6;
            this.Administation_chevaux.Text = "Administation des chevaux";
            this.Administation_chevaux.UseVisualStyleBackColor = true;
            this.Administation_chevaux.Click += new System.EventHandler(this.Administation_chevaux_Click);
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Administation_chevaux);
            this.Controls.Add(this.Gestion_résultats);
            this.Controls.Add(this.Gestion_courses);
            this.Controls.Add(this.Administation_courses);
            this.Controls.Add(this.Administation_jockeys);
            this.Controls.Add(this.Administation_entraîneurs);
            this.Name = "Home";
            this.Text = "Home";
            this.Load += new System.EventHandler(this.Home_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button Administation_entraîneurs;
        private System.Windows.Forms.Button Administation_jockeys;
        private System.Windows.Forms.Button Administation_courses;
        private System.Windows.Forms.Button Gestion_courses;
        private System.Windows.Forms.Button Gestion_résultats;
        private System.Windows.Forms.Button Administation_chevaux;
    }
}