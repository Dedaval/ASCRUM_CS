using System;
using System.Linq;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace GestionEcole
{
    public partial class MenuCours : Form
    {
        private Secretariat secretariat;

        private Sauvegarde sauvegarde;

        private bool isRefreshing = false;

        public MenuCours(Sauvegarde sauvegarde)
        {
            InitializeComponent();
            this.sauvegarde = sauvegarde;
            this.secretariat = sauvegarde.Secretariat ?? throw new ArgumentNullException(nameof(secretariat));

            AjouterEnseignants();
        }
        private void AjouterEnseignants()
        {
            if (secretariat.Enseignant == null || secretariat.Enseignant.Count == 0)
            {
                secretariat.Enseignant.Add(new Enseignant("Dupont", "Jean", new DateTime(1980, 5, 15), "001"));
                secretariat.Enseignant.Add(new Enseignant("Martin", "Marie", new DateTime(1985, 8, 22), "002"));
                secretariat.Enseignant.Add(new Enseignant("Bernard", "Paul", new DateTime(1978, 3, 10), "003"));
            }
        }
        private void MenuCours_Load(object sender, EventArgs e)
        {
            try
            {
                dgvCours.AutoGenerateColumns = false;
                dgvCours.Columns.Clear();

                dgvCours.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Code", HeaderText = "Code", Name = "Code" });
                dgvCours.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nom", HeaderText = "Nom", Name = "Nom" });
                dgvCours.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Responsable", HeaderText = "Responsable", Name = "Responsable" });

                cmbEnseignants.DataSource = secretariat.Enseignant;
                cmbEnseignants.DisplayMember = "Nom";
                                                      

                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void RefreshGrid()
        {
            sauvegarde.Sauvegarder();

            try
            {
                isRefreshing = true;

                dgvCours.ClearSelection();
                dgvCours.DataSource = null;

                 dgvCours.DataSource = secretariat.Cours.Select(c => new
                {
                    Code = c.Code,
                    Nom = c.Nom,
                    Responsable = c.Responsable != null ? $"{c.Responsable.Prenom} {c.Responsable.Nom}" : "Aucun"
                }).ToList();
            }
            finally
            {
                isRefreshing = false;
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtNomCours.Text))
                {
                    MessageBox.Show("Le code et le nom sont obligatoires.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbEnseignants.SelectedItem == null)
                {
                    MessageBox.Show("Sélectionnez un enseignant.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var cours = new Cours(
                    txtCode.Text.Trim(),
                    txtNomCours.Text.Trim(),
                    (Enseignant)cmbEnseignants.SelectedItem
                );

                secretariat.AjouterCours(cours);

                RefreshGrid();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnModifier_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCours.CurrentRow == null || dgvCours.CurrentRow.Index < 0)
                {
                    MessageBox.Show("Sélectionnez un cours.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var cellValue = dgvCours.CurrentRow.Cells["Code"].Value;
                if (cellValue == null) return;

                var cours = secretariat.Cours.FirstOrDefault(c => c.Code == cellValue.ToString());

                if (cours != null && cmbEnseignants.SelectedItem != null)
                {
                    
                    cours.ModifierInfos(txtNomCours.Text.Trim(), (Enseignant)cmbEnseignants.SelectedItem);

                    RefreshGrid();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCours.CurrentRow == null || dgvCours.CurrentRow.Index < 0)
                {
                    MessageBox.Show("Sélectionnez un cours.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var cellValue = dgvCours.CurrentRow.Cells["Code"].Value;
                if (cellValue == null) return;

                var cours = secretariat.Cours.FirstOrDefault(c => c.Code == cellValue.ToString());

                if (cours != null &&
                    MessageBox.Show($"Supprimer '{cours.Nom}' ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    secretariat.Cours.Remove(cours);

                    RefreshGrid();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvCours_SelectionChanged(object sender, EventArgs e)
        {
            if (isRefreshing) return;

            try
            {
                if (dgvCours.CurrentRow != null && dgvCours.CurrentRow.Index >= 0)
                {
                    var cellValue = dgvCours.CurrentRow.Cells["Code"].Value;
                    if (cellValue != null)
                    {
                        var cours = secretariat.Cours.FirstOrDefault(c => c.Code == cellValue.ToString());
                        if (cours != null)
                        {
                            txtCode.Text = cours.Code;
                            txtNomCours.Text = cours.Nom;

                           cmbEnseignants.SelectedItem = cours.Responsable;
                        }
                    }
                }
            }
            catch
            {
            }
        }
        private void btnRetour_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ClearForm()
        {
            txtCode.Clear();
            txtNomCours.Clear();
            cmbEnseignants.SelectedIndex = -1;
        }

    }
}