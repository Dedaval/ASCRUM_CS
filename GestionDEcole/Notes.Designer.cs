namespace GestionEcole
{
    partial class Notes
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.lblEtudiant = new System.Windows.Forms.Label();
            this.cmbEtudiant = new System.Windows.Forms.ComboBox();
            this.lblCours = new System.Windows.Forms.Label();
            this.cmbCours = new System.Windows.Forms.ComboBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.dgvNotes = new System.Windows.Forms.DataGridView();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnRetour = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).BeginInit();
            this.SuspendLayout();



            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(800, 65);
            this.panelHeader.TabIndex = 0;



            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(260, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Gestion des Notes";



            this.panelMain.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.panelMain.Controls.Add(this.lblEtudiant);
            this.panelMain.Controls.Add(this.cmbEtudiant);
            this.panelMain.Controls.Add(this.lblCours);
            this.panelMain.Controls.Add(this.cmbCours);
            this.panelMain.Controls.Add(this.lblNote);
            this.panelMain.Controls.Add(this.txtNote);
            this.panelMain.Controls.Add(this.dgvNotes);
            this.panelMain.Controls.Add(this.btnAjouter);
            this.panelMain.Controls.Add(this.btnSupprimer);
            this.panelMain.Controls.Add(this.btnRetour);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 65);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(800, 535);
            this.panelMain.TabIndex = 1;



            this.lblEtudiant.AutoSize = true;
            this.lblEtudiant.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEtudiant.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblEtudiant.Location = new System.Drawing.Point(30, 20);
            this.lblEtudiant.Name = "lblEtudiant";
            this.lblEtudiant.Size = new System.Drawing.Size(63, 19);
            this.lblEtudiant.TabIndex = 0;
            this.lblEtudiant.Text = "Étudiant";



            this.cmbEtudiant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEtudiant.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbEtudiant.FormattingEnabled = true;
            this.cmbEtudiant.Location = new System.Drawing.Point(30, 45);
            this.cmbEtudiant.Name = "cmbEtudiant";
            this.cmbEtudiant.Size = new System.Drawing.Size(220, 25);
            this.cmbEtudiant.TabIndex = 1;



            this.lblCours.AutoSize = true;
            this.lblCours.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCours.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblCours.Location = new System.Drawing.Point(270, 20);
            this.lblCours.Name = "lblCours";
            this.lblCours.Size = new System.Drawing.Size(43, 19);
            this.lblCours.TabIndex = 2;
            this.lblCours.Text = "Cours";



            this.cmbCours.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCours.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCours.FormattingEnabled = true;
            this.cmbCours.Location = new System.Drawing.Point(270, 45);
            this.cmbCours.Name = "cmbCours";
            this.cmbCours.Size = new System.Drawing.Size(220, 25);
            this.cmbCours.TabIndex = 3;



            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblNote.Location = new System.Drawing.Point(510, 20);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(74, 19);
            this.lblNote.TabIndex = 4;
            this.lblNote.Text = "Note (0-6)";



            this.txtNote.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNote.Location = new System.Drawing.Point(510, 45);
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(100, 25);
            this.txtNote.TabIndex = 5;



            this.dgvNotes.AllowUserToAddRows = false;
            this.dgvNotes.AllowUserToDeleteRows = false;
            this.dgvNotes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvNotes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNotes.BackgroundColor = System.Drawing.Color.White;
            this.dgvNotes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvNotes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvNotes.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvNotes.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
            {
                Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft,
                BackColor = System.Drawing.Color.FromArgb(52, 152, 219),
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                SelectionBackColor = System.Drawing.Color.FromArgb(52, 152, 219),
                SelectionForeColor = System.Drawing.Color.White,
                WrapMode = System.Windows.Forms.DataGridViewTriState.True
            };
            this.dgvNotes.ColumnHeadersHeight = 40;
            this.dgvNotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvNotes.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
            {
                Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft,
                BackColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9.5F),
                ForeColor = System.Drawing.Color.FromArgb(64, 64, 64),
                SelectionBackColor = System.Drawing.Color.FromArgb(230, 240, 250),
                SelectionForeColor = System.Drawing.Color.FromArgb(64, 64, 64),
                WrapMode = System.Windows.Forms.DataGridViewTriState.False
            };
            this.dgvNotes.EnableHeadersVisualStyles = false;
            this.dgvNotes.GridColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.dgvNotes.Location = new System.Drawing.Point(30, 100);
            this.dgvNotes.MultiSelect = false;
            this.dgvNotes.Name = "dgvNotes";
            this.dgvNotes.ReadOnly = true;
            this.dgvNotes.RowHeadersVisible = false;
            this.dgvNotes.RowTemplate.Height = 35;
            this.dgvNotes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNotes.Size = new System.Drawing.Size(740, 360);
            this.dgvNotes.TabIndex = 6;



            this.btnAjouter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAjouter.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnAjouter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAjouter.FlatAppearance.BorderSize = 0;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAjouter.ForeColor = System.Drawing.Color.White;
            this.btnAjouter.Location = new System.Drawing.Point(30, 475);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(120, 40);
            this.btnAjouter.TabIndex = 7;
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            //this.btnAjouter.MouseEnter += new System.EventHandler((s, e) => {
            //   this.btnAjouter.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            //});
            //this.btnAjouter.MouseLeave += new System.EventHandler((s, e) => {
            //   this.btnAjouter.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            //});



            this.btnSupprimer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSupprimer.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnSupprimer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSupprimer.FlatAppearance.BorderSize = 0;
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSupprimer.ForeColor = System.Drawing.Color.White;
            this.btnSupprimer.Location = new System.Drawing.Point(160, 475);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(120, 40);
            this.btnSupprimer.TabIndex = 8;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            //this.btnSupprimer.MouseEnter += new System.EventHandler((s, e) => {
            //    this.btnSupprimer.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            //});
            //this.btnSupprimer.MouseLeave += new System.EventHandler((s, e) => {
            //    this.btnSupprimer.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            //});



            this.btnRetour.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRetour.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
            this.btnRetour.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRetour.FlatAppearance.BorderSize = 0;
            this.btnRetour.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetour.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRetour.ForeColor = System.Drawing.Color.White;
            this.btnRetour.Location = new System.Drawing.Point(650, 475);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(120, 40);
            this.btnRetour.TabIndex = 9;
            this.btnRetour.Text = "Retour";
            this.btnRetour.UseVisualStyleBackColor = false;
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);
            //this.btnRetour.MouseEnter += new System.EventHandler((s, e) => {
            //    this.btnRetour.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            //});
            //this.btnRetour.MouseLeave += new System.EventHandler((s, e) => {
            //    this.btnRetour.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
            //});



            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(700, 500);
            this.Name = "NoteForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion des Notes";
            this.Load += new System.EventHandler(this.Notes_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion


        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblEtudiant;
        private System.Windows.Forms.ComboBox cmbEtudiant;
        private System.Windows.Forms.Label lblCours;
        private System.Windows.Forms.ComboBox cmbCours;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.DataGridView dgvNotes;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnRetour;
    }
}