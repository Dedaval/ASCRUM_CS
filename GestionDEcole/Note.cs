using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEcole
{
    public class Note
    {
        public Etudiant Etudiant { get; set; }
        public Cours Cours { get; set; }
        public double Valeur { get; set; }
        public Note(Etudiant etudiant, Cours cours, double valeur)
        {
            Etudiant = etudiant;
            Cours = cours;
            Valeur = valeur;
        }
    }
}
