namespace GestionEcole
{
    partial class MenuEtudiant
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlMain = new Panel();
            grpDetails = new GroupBox();
            dtpNaissance = new DateTimePicker();
            txtPromo = new TextBox();
            txtPrenom = new TextBox();
            txtNom = new TextBox();
            txtMatricule = new TextBox();
            lblPromo = new Label();
            lblDateNaissance = new Label();
            lblPrenom = new Label();
            lblNom = new Label();
            lblMatricule = new Label();
            grpListe = new GroupBox();
            dgvEtudiants = new DataGridView();
            pnlButtons = new Panel();
            btnRetour = new Button();
            btnSupprimer = new Button();
            btnModifier = new Button();
            btnAjouter = new Button();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            grpDetails.SuspendLayout();
            grpListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEtudiants).BeginInit();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(155, 89, 182);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1100, 80);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(342, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Gestion des Étudiants";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(236, 240, 241);
            pnlMain.Controls.Add(grpDetails);
            pnlMain.Controls.Add(grpListe);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 80);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(20);
            pnlMain.Size = new Size(1100, 570);
            pnlMain.TabIndex = 1;
            // 
            // grpDetails
            // 
            grpDetails.BackColor = Color.White;
            grpDetails.Controls.Add(dtpNaissance);
            grpDetails.Controls.Add(txtPromo);
            grpDetails.Controls.Add(txtPrenom);
            grpDetails.Controls.Add(txtNom);
            grpDetails.Controls.Add(txtMatricule);
            grpDetails.Controls.Add(lblPromo);
            grpDetails.Controls.Add(lblDateNaissance);
            grpDetails.Controls.Add(lblPrenom);
            grpDetails.Controls.Add(lblNom);
            grpDetails.Controls.Add(lblMatricule);
            grpDetails.Dock = DockStyle.Top;
            grpDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpDetails.ForeColor = Color.FromArgb(52, 73, 94);
            grpDetails.Location = new Point(20, 20);
            grpDetails.Name = "grpDetails";
            grpDetails.Padding = new Padding(15);
            grpDetails.Size = new Size(1060, 220);
            grpDetails.TabIndex = 0;
            grpDetails.TabStop = false;
            grpDetails.Text = "Informations de l'Étudiant";
            // 
            // dtpNaissance
            // 
            dtpNaissance.Font = new Font("Segoe UI", 10F);
            dtpNaissance.Format = DateTimePickerFormat.Short;
            dtpNaissance.Location = new Point(200, 125);
            dtpNaissance.Name = "dtpNaissance";
            dtpNaissance.Size = new Size(250, 25);
            dtpNaissance.TabIndex = 7;
            // 
            // txtPromo
            // 
            txtPromo.Font = new Font("Segoe UI", 10F);
            txtPromo.Location = new Point(200, 165);
            txtPromo.Name = "txtPromo";
            txtPromo.Size = new Size(250, 25);
            txtPromo.TabIndex = 9;
            // 
            // txtPrenom
            // 
            txtPrenom.Font = new Font("Segoe UI", 10F);
            txtPrenom.Location = new Point(690, 45);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(340, 25);
            txtPrenom.TabIndex = 5;
            // 
            // txtNom
            // 
            txtNom.Font = new Font("Segoe UI", 10F);
            txtNom.Location = new Point(200, 85);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(830, 25);
            txtNom.TabIndex = 3;
            // 
            // txtMatricule
            // 
            txtMatricule.Font = new Font("Segoe UI", 10F);
            txtMatricule.Location = new Point(200, 45);
            txtMatricule.Name = "txtMatricule";
            txtMatricule.Size = new Size(250, 25);
            txtMatricule.TabIndex = 1;
            // 
            // lblPromo
            // 
            lblPromo.AutoSize = true;
            lblPromo.Font = new Font("Segoe UI", 10F);
            lblPromo.Location = new Point(30, 168);
            lblPromo.Name = "lblPromo";
            lblPromo.Size = new Size(77, 19);
            lblPromo.TabIndex = 8;
            lblPromo.Text = "Promotion:";
            // 
            // lblDateNaissance
            // 
            lblDateNaissance.AutoSize = true;
            lblDateNaissance.Font = new Font("Segoe UI", 10F);
            lblDateNaissance.Location = new Point(30, 128);
            lblDateNaissance.Name = "lblDateNaissance";
            lblDateNaissance.Size = new Size(122, 19);
            lblDateNaissance.TabIndex = 6;
            lblDateNaissance.Text = "Date de naissance:";
            // 
            // lblPrenom
            // 
            lblPrenom.AutoSize = true;
            lblPrenom.Font = new Font("Segoe UI", 10F);
            lblPrenom.Location = new Point(580, 48);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(60, 19);
            lblPrenom.TabIndex = 4;
            lblPrenom.Text = "Prénom:";
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Font = new Font("Segoe UI", 10F);
            lblNom.Location = new Point(30, 88);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(42, 19);
            lblNom.TabIndex = 2;
            lblNom.Text = "Nom:";
            // 
            // lblMatricule
            // 
            lblMatricule.AutoSize = true;
            lblMatricule.Font = new Font("Segoe UI", 10F);
            lblMatricule.Location = new Point(30, 48);
            lblMatricule.Name = "lblMatricule";
            lblMatricule.Size = new Size(69, 19);
            lblMatricule.TabIndex = 0;
            lblMatricule.Text = "Matricule:";
            // 
            // grpListe
            // 
            grpListe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpListe.BackColor = Color.White;
            grpListe.Controls.Add(dgvEtudiants);
            grpListe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpListe.ForeColor = Color.FromArgb(52, 73, 94);
            grpListe.Location = new Point(20, 250);
            grpListe.Name = "grpListe";
            grpListe.Padding = new Padding(15);
            grpListe.Size = new Size(1060, 300);
            grpListe.TabIndex = 1;
            grpListe.TabStop = false;
            grpListe.Text = "Liste des Étudiants";
            // 
            // dgvEtudiants
            // 
            dgvEtudiants.AllowUserToAddRows = false;
            dgvEtudiants.AllowUserToDeleteRows = false;
            dgvEtudiants.BackgroundColor = Color.White;
            dgvEtudiants.BorderStyle = BorderStyle.None;
            dgvEtudiants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEtudiants.Dock = DockStyle.Fill;
            dgvEtudiants.Location = new Point(15, 33);
            dgvEtudiants.MultiSelect = false;
            dgvEtudiants.Name = "dgvEtudiants";
            dgvEtudiants.ReadOnly = true;
            dgvEtudiants.RowHeadersWidth = 51;
            dgvEtudiants.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEtudiants.Size = new Size(1030, 252);
            dgvEtudiants.TabIndex = 0;
            dgvEtudiants.CellContentClick += dgvEtudiants_CellContentClick;
            // 
            // pnlButtons
            // 
            pnlButtons.BackColor = Color.White;
            pnlButtons.BorderStyle = BorderStyle.FixedSingle;
            pnlButtons.Controls.Add(btnRetour);
            pnlButtons.Controls.Add(btnSupprimer);
            pnlButtons.Controls.Add(btnModifier);
            pnlButtons.Controls.Add(btnAjouter);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 650);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(1100, 70);
            pnlButtons.TabIndex = 2;
            // 
            // btnRetour
            // 
            btnRetour.BackColor = Color.FromArgb(149, 165, 166);
            btnRetour.Cursor = Cursors.Hand;
            btnRetour.FlatAppearance.BorderSize = 0;
            btnRetour.FlatStyle = FlatStyle.Flat;
            btnRetour.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRetour.ForeColor = Color.White;
            btnRetour.Location = new Point(940, 15);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(140, 40);
            btnRetour.TabIndex = 3;
            btnRetour.Text = "← Retour";
            btnRetour.UseVisualStyleBackColor = false;
            btnRetour.Click += btnRetour_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.BackColor = Color.FromArgb(231, 76, 60);
            btnSupprimer.Cursor = Cursors.Hand;
            btnSupprimer.FlatAppearance.BorderSize = 0;
            btnSupprimer.FlatStyle = FlatStyle.Flat;
            btnSupprimer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.Location = new Point(320, 15);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(140, 40);
            btnSupprimer.TabIndex = 2;
            btnSupprimer.Text = "🗑 Supprimer";
            btnSupprimer.UseVisualStyleBackColor = false;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnModifier
            // 
            btnModifier.BackColor = Color.FromArgb(243, 156, 18);
            btnModifier.Cursor = Cursors.Hand;
            btnModifier.FlatAppearance.BorderSize = 0;
            btnModifier.FlatStyle = FlatStyle.Flat;
            btnModifier.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnModifier.ForeColor = Color.White;
            btnModifier.Location = new Point(170, 15);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(140, 40);
            btnModifier.TabIndex = 1;
            btnModifier.Text = "✎ Modifier";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.FromArgb(46, 204, 113);
            btnAjouter.Cursor = Cursors.Hand;
            btnAjouter.FlatAppearance.BorderSize = 0;
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAjouter.ForeColor = Color.White;
            btnAjouter.Location = new Point(20, 15);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(140, 40);
            btnAjouter.TabIndex = 0;
            btnAjouter.Text = "✓ Ajouter";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // MenuEtudiant
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 720);
            Controls.Add(pnlMain);
            Controls.Add(pnlButtons);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1116, 759);
            Name = "MenuEtudiant";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des Étudiants";
            Load += MenuEtudiant_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            grpDetails.ResumeLayout(false);
            grpDetails.PerformLayout();
            grpListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEtudiants).EndInit();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.DateTimePicker dtpNaissance;
        private System.Windows.Forms.TextBox txtPromo;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.TextBox txtMatricule;
        private System.Windows.Forms.Label lblPromo;
        private System.Windows.Forms.Label lblDateNaissance;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblMatricule;
        private System.Windows.Forms.GroupBox grpListe;
        private System.Windows.Forms.DataGridView dgvEtudiants;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnRetour;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnAjouter;
    }
}