using Boogle;

namespace BoogleTest
{
    [TestClass]
    public sealed class DeTests
    {
        // Crée la liste des lettres autorisées de A à Z, comme si on l'avait lue dans Lettre.txt.
        private List<char> LettresAutorisees()
        {
            List<char> lettres = new List<char>();
            for (char c = 'A'; c <= 'Z'; c++)
            {
                lettres.Add(c);
            }
            return lettres;
        }

        // Un dé avec moins de 6 faces doit être refusé.
        [TestMethod]
        public void Constructeur_MoinsDe6Faces_LanceException()
        {
            char[] faces = { 'A', 'B', 'C' };

            try
            {
                new De(faces, LettresAutorisees());
            }
            catch (Exception)
            {
                return;
            }
            Assert.Fail("Un dé avec 3 faces a été accepté");
        }

        // Un dé avec une lettre qui n'est pas dans Lettre.txt doit être refusé.
        [TestMethod]
        public void Constructeur_LettreNonAutorisee_LanceException()
        {
            char[] faces = { 'A', 'B', 'C', 'D', 'E', '@' };

            try
            {
                new De(faces, LettresAutorisees());
            }
            catch (Exception)
            {
                return;
            }
            Assert.Fail("Un dé avec la lettre '@' a été accepté");
        }

        // Un dé avec deux fois la même lettre doit être refusé.
        [TestMethod]
        public void Constructeur_DeuxFoisMemeLettre_LanceException()
        {
            char[] faces = { 'E', 'A', 'R', 'E', 'S', 'L' };

            try
            {
                new De(faces, LettresAutorisees());
            }
            catch (Exception)
            {
                return;
            }
            Assert.Fail("Un dé avec deux fois la lettre E a été accepté");
        }

        /// Avant le premier lancer, la lettre visible est la première face.
        [TestMethod]
        public void Constructeur_FacesValides_LettreVisibleEstLaPremiere()
        {
            char[] faces = { 'E', 'A', 'R', 'T', 'S', 'L' };

            De de = new De(faces, LettresAutorisees());

            Assert.AreEqual('E', de.LettreVisible);
        }

        /// Après un lancer, la lettre visible est toujours une des 6 faces du dé.
        [TestMethod]
        public void Lance_LettreVisibleEstUneDesFaces()
        {
            char[] faces = { 'E', 'A', 'R', 'T', 'S', 'L' };
            De de = new De(faces, LettresAutorisees());
            Random r = new Random();

            for (int i = 0; i < 100; i++)
            {
                de.Lance(r);
                Assert.IsTrue(faces.Contains(de.LettreVisible));
            }
        }

        /// Modifier le tableau de départ ne doit pas changer les faces du dé (grâce au Clone).
        [TestMethod]
        public void Constructeur_ModifTableauDOrigine_DeNeChangePas()
        {
            char[] faces = { 'E', 'A', 'R', 'T', 'S', 'L' };
            De de = new De(faces, LettresAutorisees());

            faces[0] = 'Z';

            Assert.AreEqual('E', de.Faces[0]);
        }
    }
}