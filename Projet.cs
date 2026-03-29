using System;

namespace TP_GestionNotes
{
    public class Projet
    {
        private string libelle;
        private double note;

        // Procédure Init(chaine p_libelle, réel p_note)
        public void Init(string p_libelle, double p_note)
        {
            this.libelle = p_libelle;
            this.note = p_note;
        }

        // Fonction Chaine GetLibelle()
        public string GetLibelle()
        {
            return this.libelle;
        }

        // Fonction Réel GetNote()
        public double GetNote()
        {
            return this.note;
        }
    }
}
