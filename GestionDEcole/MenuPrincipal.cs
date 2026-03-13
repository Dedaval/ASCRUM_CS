using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionEcole;
using static System.Windows.Forms.DataFormats;

namespace GestionEcole
{
    public partial class MenuPrincipal : Form
    {
        private Secretariat secretariat;

        private Sauvegarde sauvegarde;

        public MenuPrincipal()
        {
            InitializeComponent();

           
            sauvegarde = new Sauvegarde();

            secretariat = sauvegarde.Secretariat;
        }
        private void MenuPrincipal_Load(object sender, EventArgs e)
        {
            
        }
        private void btnEtudiants_Click_1(object sender, EventArgs e)
        {
            MenuEtudiant form2 = new MenuEtudiant(sauvegarde);

            this.Hide();

            form2.ShowDialog();

            this.Show();
        }
        private void btnCours_Click(object sender, EventArgs e)
        {
            MenuCours form3 = new MenuCours(sauvegarde);

            this.Hide();

            form3.ShowDialog();

            this.Show();
        }
        private void btnInscriptions_Click(object sender, EventArgs e)
        {

        }
        private void btnNotes_Click(object sender, EventArgs e)
        {
            Notes form5 = new Notes(sauvegarde);

            this.Hide();

            form5.ShowDialog();

            this.Show();
        }
        private void btnConsultation_Click(object sender, EventArgs e)
        {
        }
    }
}