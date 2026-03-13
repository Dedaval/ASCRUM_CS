using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEcole
{
    public class Cours
    {
        public string Code { get; private set; }

        public string Nom { get; private set; }

        public Enseignant Responsable { get; private set; }

        public Cours(string code, string nom, Enseignant responsable)
        {
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(nom))
                throw new ArgumentException("Code ou nom du cours invalide.");
            Code = code;
            Nom = nom;
            Responsable = responsable ?? throw new ArgumentNullException("Responsable");
        }
        public void ModifierInfos(string nouveauNom, Enseignant nouveauResponsable)
        {
            if (!string.IsNullOrWhiteSpace(nouveauNom)) Nom = nouveauNom;
            if (nouveauResponsable != null) Responsable = nouveauResponsable;
        }

        public override string ToString() => $"{Code} - {Nom} ({Responsable.Prenom} {Responsable.Nom})";

        public override bool Equals(object obj)
        {
            return obj is Cours cours && this.Code == cours.Code;
        }

        public override int GetHashCode() => Code.GetHashCode();
    }
}
