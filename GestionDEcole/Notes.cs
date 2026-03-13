using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionEcole
{
    public partial class Notes : Form
    {
        private Secretariat secretariat;

        private Sauvegarde sauvegarde;
        public Notes(Sauvegarde sauvegarde)
        {
            InitializeComponent();

            secretariat = sauvegarde.Secretariat;

            this.sauvegarde = sauvegarde;
        }

        private void Notes_Load(object sender, EventArgs e)
        {
            dgvNotes.AutoGenerateColumns = false;
            dgvNotes.Columns.Clear();

            dgvNotes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EtudiantNom", HeaderText = "Étudiant" });
            dgvNotes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CoursNom", HeaderText = "Cours" });
            dgvNotes.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Valeur", HeaderText = "Note" });

            cmbEtudiant.DataSource = secretariat.Etudiants;
            cmbEtudiant.DisplayMember = "NomComplet";
            cmbCours.DataSource = secretariat.Cours;
            cmbCours.DisplayMember = "Nom";

            ActualiserNotes();
        }
        private void ActualiserNotes()
        {
            sauvegarde.Sauvegarder();

            dgvNotes.DataSource = secretariat.Notes.Select(n => new
            {
                EtudiantNom = n.Etudiant.Nom,
                CoursNom = n.Cours.Nom,
                Valeur = n.Valeur
            }).ToList();
        }
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtNote.Text, out double note) || note < 0 || note > 6)
            {
                MessageBox.Show("Note invalide (0-6)");
                return;
            }

            var etudiant = (Etudiant)cmbEtudiant.SelectedItem;

            var cours = (Cours)cmbCours.SelectedItem;

            secretariat.Notes.Add(new Note(etudiant, cours, note));

            ActualiserNotes();

            txtNote.Clear();
        }
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvNotes.SelectedRows.Count == 0) return;

            var index = dgvNotes.SelectedRows[0].Index;

            secretariat.Notes.RemoveAt(index);

            ActualiserNotes();
        }
        private void btnRetour_Click(object sender, EventArgs e) => Close();
    }
}
