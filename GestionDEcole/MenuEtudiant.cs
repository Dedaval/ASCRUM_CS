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
    public partial class MenuEtudiant : Form
    {
        private Secretariat secretariat;

        private Sauvegarde sauvegarde;

        private bool isRefreshing = false;

        public MenuEtudiant(Sauvegarde sauvegarde)
        {
            InitializeComponent();
            this.sauvegarde = sauvegarde;
            this.secretariat = sauvegarde.Secretariat ?? throw new ArgumentNullException(nameof(secretariat));
        }
        private void MenuEtudiant_Load(object sender, EventArgs e)
        {
            try
            {
                dgvEtudiants.AutoGenerateColumns = false;
                dgvEtudiants.Columns.Clear();

                dgvEtudiants.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Matricule", HeaderText = "Matricule", Name = "Matricule" });
                dgvEtudiants.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nom", HeaderText = "Nom", Name = "Nom" });
                dgvEtudiants.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Prenom", HeaderText = "Prénom", Name = "Prenom" });
                dgvEtudiants.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DateNaissance", HeaderText = "Date de Naissance", Name = "DateNaissance" });
                dgvEtudiants.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Promo", HeaderText = "Promo", Name = "Promo" });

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

                dgvEtudiants.ClearSelection();
                dgvEtudiants.DataSource = null;

                dgvEtudiants.DataSource = new BindingList<Etudiant>(secretariat.Etudiants);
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
                if (string.IsNullOrWhiteSpace(txtMatricule.Text) ||
                    string.IsNullOrWhiteSpace(txtNom.Text) ||
                    string.IsNullOrWhiteSpace(txtPrenom.Text))
                {
                    MessageBox.Show("Veuillez remplir tous les champs obligatoires.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (secretariat.Etudiants.Any(etu => etu.Matricule == txtMatricule.Text.Trim()))
                {
                    MessageBox.Show("Ce matricule existe déjà.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                 secretariat.Etudiants.Add(new Etudiant(
                    txtNom.Text.Trim(),
                    txtPrenom.Text.Trim(),
                    dtpNaissance.Value,
                    txtMatricule.Text.Trim(),
                    txtPromo.Text.Trim()
                ));

                RefreshGrid();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        } private void btnModifier_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvEtudiants.CurrentRow == null || dgvEtudiants.CurrentRow.Index < 0)
                {
                    MessageBox.Show("Sélectionnez un étudiant.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var cellValue = dgvEtudiants.CurrentRow.Cells["Matricule"].Value;
                if (cellValue == null) return;

                var etudiant = secretariat.Etudiants.FirstOrDefault(etu => etu.Matricule == cellValue.ToString());
                if (etudiant != null)
                {
                    etudiant.Nom = txtNom.Text.Trim();
                    etudiant.Prenom = txtPrenom.Text.Trim();
                    etudiant.DateNaissance = dtpNaissance.Value;
                    etudiant.Promo = txtPromo.Text.Trim();
                    etudiant.Matricule = txtMatricule.Text.Trim();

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
                if (dgvEtudiants.CurrentRow == null || dgvEtudiants.CurrentRow.Index < 0)
                {
                    MessageBox.Show("Sélectionnez un étudiant.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var cellValue = dgvEtudiants.CurrentRow.Cells["Matricule"].Value;
                if (cellValue == null) return;

                var etudiant = secretariat.Etudiants.FirstOrDefault(etu => etu.Matricule == cellValue.ToString());

                if (etudiant != null &&
                    MessageBox.Show("Confirmer la suppression ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    secretariat.Etudiants.Remove(etudiant);

                    RefreshGrid();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnRetour_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearForm()
        {
            txtMatricule.Clear();
            txtNom.Clear();
            txtPrenom.Clear();
            dtpNaissance.Value = DateTime.Now;
            txtPromo.Clear();
        }private void dgvEtudiants_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (isRefreshing) return;

            try
            {
                if (dgvEtudiants.CurrentRow != null && dgvEtudiants.CurrentRow.Index >= 0)
                {
                    var cellValue = dgvEtudiants.CurrentRow.Cells["Matricule"].Value;
                    if (cellValue != null)
                    {
                        var etudiant = secretariat.Etudiants.FirstOrDefault(etu => etu.Matricule == cellValue.ToString());
                        if (etudiant != null)
                        {
                            txtMatricule.Text = etudiant.Matricule ?? string.Empty;
                            txtNom.Text = etudiant.Nom ?? string.Empty;
                            txtPrenom.Text = etudiant.Prenom ?? string.Empty;
                            dtpNaissance.Value = etudiant.DateNaissance;
                            txtPromo.Text = etudiant.Promo ?? string.Empty;
                        }
                    }
                }
            }
            catch
            {
            }
        }
    }

}

