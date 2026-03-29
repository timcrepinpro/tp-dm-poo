using System;

namespace TP_GestionNotes
{
    class Program
    {
        static void Main(string[] args)
        {
            // Extrait d'une partie du programme à compléter
            Etudiant etu = new Etudiant();
            etu.Init("Martinez", "Jean");

            // Compléter : ajouter le projet "Gestion des étudiants" avec la note 17,5
            Projet p1 = new Projet();
            p1.Init("Gestion des étudiants", 17.5);
            etu.AjouterProjet(p1);

            // Affichage pour vérifier
            Console.WriteLine("Étudiant : " + etu.GetPrenom() + " " + etu.GetNom());
            Console.WriteLine("Nombre de projets : " + etu.GetNbProjets());
            Console.WriteLine("Moyenne : " + etu.GetMoyenne());
            Console.WriteLine("Meilleur projet : " + etu.MeilleurProjet().GetLibelle() + " avec la note de " + etu.MeilleurProjet().GetNote());

            // Test supplémentaire avec un autre projet
            Projet p2 = new Projet();
            p2.Init("Base de données", 12.0);
            etu.AjouterProjet(p2);

            Console.WriteLine("\nAprès ajout d'un deuxième projet :");
            Console.WriteLine("Nombre de projets : " + etu.GetNbProjets());
            Console.WriteLine("Moyenne : " + etu.GetMoyenne());
            Console.WriteLine("Meilleur projet : " + etu.MeilleurProjet().GetLibelle() + " avec la note de " + etu.MeilleurProjet().GetNote());
        }
    }
}
