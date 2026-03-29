using System;

namespace TP_GestionNotes
{
    public class Etudiant
    {
        private string nom;
        private string prenom;
        private Projet[] tabProjets = new Projet[20];
        private int nbProjets;

        // Procédure Init(chaine p_nom, chaine p_prenom)
        public void Init(string p_nom, string p_prenom)
        {
            this.nom = p_nom;
            this.prenom = p_prenom;
            this.nbProjets = 0;
        }

        // Fonction Chaine GetNom()
        public string GetNom()
        {
            return this.nom;
        }

        // Fonction Chaine GetPrénom()
        public string GetPrenom()
        {
            return this.prenom;
        }

        // Fonction Entier GetNbProjets()
        public int GetNbProjets()
        {
            return this.nbProjets;
        }

        // Procédure AjouterProjet(Projet p_leProjet)
        public void AjouterProjet(Projet p_leProjet)
        {
            if (this.nbProjets < 20)
            {
                this.tabProjets[this.nbProjets] = p_leProjet;
                this.nbProjets++;
            }
        }

        // Fonction réel GetMoyenne()
        public double GetMoyenne()
        {
            double somme = 0;
            for (int i = 0; i < this.nbProjets; i++)
            {
                somme += this.tabProjets[i].GetNote();
            }
            return somme / this.nbProjets;
        }

        // Fonction Projet MeilleurProjet()
        public Projet MeilleurProjet()
        {
            Projet meilleur = this.tabProjets[0];
            for (int i = 1; i < this.nbProjets; i++)
            {
                if (this.tabProjets[i].GetNote() > meilleur.GetNote())
                {
                    meilleur = this.tabProjets[i];
                }
            }
            return meilleur;
        }
    }
}
