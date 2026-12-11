using Boogle;

namespace BoogleTest
{
    [TestClass]
    public sealed class JoueurTests
    {
        // Un joueur sans nom ne doit pas pouvoir être créé.
        [TestMethod]
        public void Constructeur_NomVide_LanceException()
        {
            try
            {
                new Joueur("");
            }
            catch (Exception)
            {
                return;
            }
            Assert.Fail("Un joueur sans nom a été accepté");
        }

        // Un joueur qui vient d'être créé a le bon nom et un score de 0.
        [TestMethod]
        public void Constructeur_NomValide_ScoreAZero()
        {
            Joueur joueur = new Joueur("Sarah");

            Assert.AreEqual("Sarah", joueur.Nom);
            Assert.AreEqual(0, joueur.Score);
        }

        // Contain renvoie true pour un mot ajouté, false pour un mot jamais trouvé.
        [TestMethod]
        public void Contain_MotAjoute_RenvoieVrai()
        {
            Joueur joueur = new Joueur("Sarah");

            joueur.Add_Mot("BAR");

            Assert.IsTrue(joueur.Contain("BAR"));
            Assert.IsFalse(joueur.Contain("SAC"));
        }

        // Ajouter deux fois le même mot doit donner 2 occurrences.
        [TestMethod]
        public void AddMot_DeuxFois_DeuxOccurrences()
        {
            Joueur joueur = new Joueur("Sarah");

            joueur.Add_Mot("ARC");
            joueur.Add_Mot("ARC");

            Assert.AreEqual(2, joueur.MotsTrouves["ARC"]);
        }

        // Ajouter des points positifs fait augmenter le score.
        [TestMethod]
        public void AjouterPoints_Positif_ScoreAugmente()
        {
            Joueur joueur = new Joueur("Sarah");

            joueur.AjouterPoints(5);
            joueur.AjouterPoints(3);

            Assert.AreEqual(8, joueur.Score);
        }

        // Ajouter des points négatifs doit être refusé.
        [TestMethod]
        public void AjouterPoints_Negatif_LanceException()
        {
            Joueur joueur = new Joueur("Sarah");

            try
            {
                joueur.AjouterPoints(-5);
            }
            catch (Exception)
            {
                return;
            }
            Assert.Fail("Des points négatifs ont été acceptés");
        }
    }
}