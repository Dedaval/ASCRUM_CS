namespace GestionEcole
{
    partial class MenuPrincipal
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
            btnEtudiants = new Button();
            btnCours = new Button();
            btnInscriptions = new Button();
            btnNotes = new Button();
            btnConsultation = new Button();
            SuspendLayout();

            btnEtudiants.BackColor = Color.FromArgb(0, 120, 215);
            btnEtudiants.FlatAppearance.BorderColor = Color.FromArgb(0, 120, 215);
            btnEtudiants.FlatAppearance.BorderSize = 0;
            btnEtudiants.FlatStyle = FlatStyle.Flat;
            btnEtudiants.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEtudiants.ForeColor = Color.White;
            btnEtudiants.Location = new Point(284, 80);
            btnEtudiants.Name = "btnEtudiants";
            btnEtudiants.Size = new Size(200, 50);
            btnEtudiants.TabIndex = 1;
            btnEtudiants.Text = "Étudiants";
            btnEtudiants.UseVisualStyleBackColor = false;
            btnEtudiants.Click += btnEtudiants_Click_1;



            btnCours.BackColor = Color.FromArgb(0, 120, 215);
            btnCours.FlatAppearance.BorderColor = Color.FromArgb(0, 120, 215);
            btnCours.FlatAppearance.BorderSize = 0;
            btnCours.FlatStyle = FlatStyle.Flat;
            btnCours.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCours.ForeColor = Color.White;
            btnCours.Location = new Point(284, 145);
            btnCours.Name = "btnCours";
            btnCours.Size = new Size(200, 50);
            btnCours.TabIndex = 2;
            btnCours.Text = "Cours";
            btnCours.UseVisualStyleBackColor = false;
            btnCours.Click += btnCours_Click;



            btnInscriptions.BackColor = Color.FromArgb(0, 120, 215);
            btnInscriptions.FlatAppearance.BorderColor = Color.FromArgb(0, 120, 215);
            btnInscriptions.FlatAppearance.BorderSize = 0;
            btnInscriptions.FlatStyle = FlatStyle.Flat;
            btnInscriptions.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInscriptions.ForeColor = Color.White;
            btnInscriptions.Location = new Point(284, 210);
            btnInscriptions.Name = "btnInscriptions";
            btnInscriptions.Size = new Size(200, 50);
            btnInscriptions.TabIndex = 3;
            btnInscriptions.Text = "Inscriptions";
            btnInscriptions.UseVisualStyleBackColor = false;
            btnInscriptions.Click += btnInscriptions_Click;



            btnNotes.BackColor = Color.FromArgb(0, 120, 215);
            btnNotes.FlatAppearance.BorderColor = Color.FromArgb(0, 120, 215);
            btnNotes.FlatAppearance.BorderSize = 0;
            btnNotes.FlatStyle = FlatStyle.Flat;
            btnNotes.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNotes.ForeColor = Color.White;
            btnNotes.Location = new Point(284, 275);
            btnNotes.Name = "btnNotes";
            btnNotes.Size = new Size(200, 50);
            btnNotes.TabIndex = 4;
            btnNotes.Text = "Notes";
            btnNotes.UseVisualStyleBackColor = false;
            btnNotes.Click += btnNotes_Click;



            btnConsultation.BackColor = Color.FromArgb(0, 120, 215);
            btnConsultation.FlatAppearance.BorderColor = Color.FromArgb(0, 120, 215);
            btnConsultation.FlatAppearance.BorderSize = 0;
            btnConsultation.FlatStyle = FlatStyle.Flat;
            btnConsultation.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConsultation.ForeColor = Color.White;
            btnConsultation.Location = new Point(284, 340);
            btnConsultation.Name = "btnConsultation";
            btnConsultation.Size = new Size(200, 50);
            btnConsultation.TabIndex = 5;
            btnConsultation.Text = "Consultation";
            btnConsultation.UseVisualStyleBackColor = false;
            btnConsultation.Click += btnConsultation_Click;



            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(800, 500);
            Controls.Add(btnEtudiants);
            Controls.Add(btnCours);
            Controls.Add(btnInscriptions);
            Controls.Add(btnNotes);
            Controls.Add(btnConsultation);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MenuPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu Principal";
            Load += MenuPrincipal_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEtudiants;
        private Button btnCours;
        private Button btnInscriptions;
        private Button btnNotes;
        private Button btnConsultation;
    }
}