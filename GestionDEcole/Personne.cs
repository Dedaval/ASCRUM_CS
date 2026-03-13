using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEcole
{
    public abstract class Personne
    {
        private string nom;
        private string prenom;
        private DateTime dateNaissance;

        public string Nom
        {
            get => nom;
            set => nom = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Nom invalide") : value;
        }

        public string Prenom
        {
            get => prenom;
            set => prenom = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Prénom invalide") : value;
        }
        public DateTime DateNaissance
        {
            get => dateNaissance;
            set => dateNaissance = value > DateTime.Now ? throw new ArgumentException("Date invalide") : value;
        }
        public int Age => DateTime.Now.Year - DateNaissance.Year;

        
        public Personne(string nom, string prenom, DateTime dateNaissance)
        {
            Nom = nom;
            Prenom = prenom;
            DateNaissance = dateNaissance;
        }

        public override string ToString() => $"{Prenom} {Nom} ({DateNaissance.ToShortDateString()})";
    }
}
