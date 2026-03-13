using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEcole
{
    sealed public class Inscription
    {
        public Etudiant Etudiant { get; }
        public Cours Cours { get; }
        public List<Note> Notes { get; }
        public Inscription(Etudiant etudiant, Cours cours)
        {
            this.Etudiant = etudiant ?? throw new ArgumentNullException("Etudiant");
            this.Cours = cours ?? throw new ArgumentNullException("Cours");
            this.Notes = new List<Note>();
        }

        public void AjouterNote(Note note)
        {
            int minNote = 0;
            int maxNote = 0;

            if (note.Valeur < minNote || note.Valeur > maxNote)
                throw new ArgumentOutOfRangeException($"Note invalide (doit être entre {minNote} et {maxNote}).");

            Notes.Add(note);
        }

        public double CalculerMoyenne()
        {
            if (Notes.Count == 0)
                return 0;

            double total = 0;
            double totalNotes = Notes.Count;

            for (int i = 0; i < totalNotes; i++)
            {
                total += Notes[i].Valeur;
            }

            return total / totalNotes;
        }
        public override string ToString() => $"{Etudiant.Matricule} est inscrit au {Cours.Code}";
    }
}