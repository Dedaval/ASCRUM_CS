using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEcole
{
    public class Enseignant : Personne
    {
        public string Specialite { get; set; }
        public Enseignant(string nom, string prenom, DateTime dateNaissance, string specialite)
            : base(nom, prenom, dateNaissance)
        {
            Specialite = specialite;
        }
        public override string ToString() => $"Prof. {base.ToString()} - Spécialité: {Specialite}";
    }
}
