using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEcole
{
    public class Sauvegarde
    {
        private const string FILE_PATH = "secreteriat.json";

        private Secretariat _secretariat;

        
        public Sauvegarde()
        {
            Charger();
        }

        
        public Secretariat Secretariat { get => _secretariat; }

        public bool Sauvegarder()
        {
            try
            {
                string json = JsonConvert.SerializeObject(_secretariat, Formatting.Indented);

                File.WriteAllText(FILE_PATH, json);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la sauvegarde : {ex.Message}",
                    "Erreur sauvegarde donnée",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }
        private bool Charger()
        {
            try
            {
                if (!File.Exists(FILE_PATH))
                {
                    _secretariat = new Secretariat();
                    return true;
                }

                string jsonData = File.ReadAllText(FILE_PATH);

                _secretariat = JsonConvert.DeserializeObject<Secretariat>(jsonData) ?? new Secretariat();
                return true;
            }
            catch (Exception ex)
            {
                 _secretariat = new Secretariat();

                MessageBox.Show($"Erreur lors du chargement des données : {ex.Message}",
                    "Erreur chargement donnée",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

    }
}

