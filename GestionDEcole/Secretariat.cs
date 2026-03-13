using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEcole
{
    public class Secretariat
    {

        public List<Etudiant> Etudiants { get; set; } = new List<Etudiant>();
        public List<Cours> Cours { get; set; } = new List<Cours>();

        public List<Note> Notes { get; set; } = new List<Note>();
        public List<Enseignant> Enseignant { get; set; } = new List<Enseignant>();
        public void AjouterEtudiant(Etudiant e)
        {
            if (Etudiants.Exists(x => x.Matricule == e.Matricule))
                throw new Exception("Étudiant déjà existant !");
            Etudiants.Add(e);
        }

        public void AjouterCours(Cours c)
        {
            if (Cours.Exists(x => x.Code == c.Code))
                throw new Exception("Cours déjà existant !");
            Cours.Add(c);
        }

        public Secretariat()
        {

        }
    }
}
