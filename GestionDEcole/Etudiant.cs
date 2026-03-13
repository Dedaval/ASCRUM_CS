using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GestionEcole
{
    public class Etudiant : Personne
    {
        private string matricule;
        private string promo;
        public string Matricule
        {
            get => matricule;
            set => matricule = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Matricule invalide") : value;
        }
        public string Promo
        {
            get => promo;
            set => promo = value;
        }
        public Etudiant(string nom, string prenom, DateTime dateNaissance, string matricule)
            : base(nom, prenom, dateNaissance)
        {
            Matricule = matricule;
            Promo = "Inconnue";
        }
        [JsonConstructor]
        public Etudiant(string nom, string prenom, DateTime dateNaissance, string matricule, string promo)
            : base(nom, prenom, dateNaissance)
        {
            Matricule = matricule;
            Promo = promo;
        }
        public override string ToString() => $"{Matricule} - {base.ToString()} (Promo: {Promo})";

        public override bool Equals(object obj)
        {
            return obj is Etudiant etu && this.Matricule == etu.Matricule;
        }
        public override int GetHashCode() => Matricule.GetHashCode();
    }
}
