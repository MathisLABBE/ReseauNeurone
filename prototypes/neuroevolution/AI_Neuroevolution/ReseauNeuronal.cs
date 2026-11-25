namespace AI_Neuroevolution
{
    public class ReseauNeuronal
    {
        #region [Attributs]
        // Length 0 => Nombre de noeuds de la couche actuelle
        // Length 1 => Nombre de noeuds de la couche suivante
        private List<float[,]> PoidsParCouche = new List<float[,]>();
        private List<float[]> BiaisParCouche = new List<float[]>();
        private List<float[]> ValeurNoeudParCouche = new List<float[]>();
        private int[] ArchitectureReseau;
        private float Score = 0;

        private int NbCouches => PoidsParCouche.Count + 1;

        private Random Aleatoire = new Random();
        #endregion


        #region [Initialisation]
        public ReseauNeuronal()
            : this([1, 3, 2])
        {
        }

        public ReseauNeuronal(int[] pArchitectureReseau)
        {
            ArchitectureReseau = (int[])pArchitectureReseau.Clone();
            InitialiserReseau(ArchitectureReseau, Aleatoire);
        }

        public ReseauNeuronal(ReseauNeuronal pReseauNeuronal)
        {
            ArchitectureReseau = (int[])pReseauNeuronal.ArchitectureReseau.Clone();
            CopierReseau(pReseauNeuronal);
        }

        private void InitialiserReseau(int[] pArchitectureReseau, Random pRandom)
        {
            BiaisParCouche.Clear();
            PoidsParCouche.Clear();

            for (int lCouche = 1; lCouche < pArchitectureReseau.Length; lCouche++)
            {
                // Initialisation des biais
                float[] lCoucheBiais = new float[pArchitectureReseau[lCouche]];
                for (int lBiais = 0; lBiais < pArchitectureReseau[lCouche]; lBiais++)
                {
                    lCoucheBiais[lBiais] = (float)(pRandom.NextDouble() * 2 - 1);
                }
                BiaisParCouche.Add(lCoucheBiais);

                // Initialisation des poids
                float[,] lCouchePoids = new float[pArchitectureReseau[lCouche - 1], pArchitectureReseau[lCouche]];
                for (int lNoeudPrecedent = 0; lNoeudPrecedent < pArchitectureReseau[lCouche - 1]; lNoeudPrecedent++)
                {
                    for (int lNoeudSuivant = 0; lNoeudSuivant < pArchitectureReseau[lCouche]; lNoeudSuivant++)
                    {
                        lCouchePoids[lNoeudPrecedent, lNoeudSuivant] = (float)(pRandom.NextDouble() * 2 - 1);
                    }
                }
                PoidsParCouche.Add(lCouchePoids);
            }
        }

        private void CopierReseau(ReseauNeuronal pReseauNeuronal)
        {
            BiaisParCouche.Clear();
            PoidsParCouche.Clear();

            for (int lCouche = 1; lCouche < pReseauNeuronal.PoidsParCouche.Count; lCouche++)
            {
                int lNbNoeudsPrecedents = pReseauNeuronal.PoidsParCouche[lCouche].GetLength(0);
                int lNbNoeudsSuivants = pReseauNeuronal.PoidsParCouche[lCouche].GetLength(1);

                // Copie des biais
                float[] lCoucheBiais = new float[lNbNoeudsSuivants];
                for (int lBiais = 0; lBiais < lNbNoeudsSuivants; lBiais++)
                {
                    lCoucheBiais[lBiais] = pReseauNeuronal.BiaisParCouche[lCouche][lBiais];
                }

                // Copie des poids
                float[,] lCouchePoids = new float[lNbNoeudsPrecedents, lNbNoeudsSuivants];
                for (int lNoeudPrecedent = 0; lNoeudPrecedent < lNbNoeudsPrecedents; lNoeudPrecedent++)
                {
                    for (int lNoeudSuivant = 0; lNoeudSuivant < lNbNoeudsSuivants; lNoeudSuivant++)
                    {
                        lCouchePoids[lNoeudPrecedent, lNoeudSuivant] = pReseauNeuronal.PoidsParCouche[lCouche][lNoeudPrecedent, lNoeudSuivant];
                    }
                }
            }
        }
        #endregion

        #region [Fonctions Principales]
        private List<float> Forward(float[] pListeValeursEntree)
        {
            List<float> lListeValeursActuelles = new List<float>();
            ValeurNoeudParCouche.Clear();
            ValeurNoeudParCouche.Add(new float[pListeValeursEntree.Length]);

            for (int lValeurEntree = 0; lValeurEntree < pListeValeursEntree.Length; lValeurEntree++)
            {
                lListeValeursActuelles.Add(pListeValeursEntree[lValeurEntree]);
                ValeurNoeudParCouche[0][lValeurEntree] = pListeValeursEntree[lValeurEntree];
            }

            List<float> lListeValeursSuivante = new List<float>();

            for (int lCouche = 0; lCouche < NbCouches - 1; lCouche++)
            {
                int lNbNoeudsActuels = PoidsParCouche[lCouche].GetLength(0);
                int lNbNoeudsSuivants = PoidsParCouche[lCouche].GetLength(1);

                ValeurNoeudParCouche.Add(new float[lNbNoeudsSuivants]);

                for (int lNoeudSuivant = 0; lNoeudSuivant < lNbNoeudsSuivants; lNoeudSuivant++)
                {
                    lListeValeursSuivante.Add(0);

                    for (int lNoeudActuel = 0; lNoeudActuel < lNbNoeudsActuels; lNoeudActuel++)
                    {
                        float lValeurNoeudActuel = lListeValeursActuelles[lNoeudActuel];
                        lListeValeursSuivante[lNoeudSuivant] += lValeurNoeudActuel * PoidsParCouche[lCouche][lNoeudActuel, lNoeudSuivant];
                    }

                    lListeValeursSuivante[lNoeudSuivant] += BiaisParCouche[lCouche][lNoeudSuivant];
                    lListeValeursSuivante[lNoeudSuivant] = Sigmoid(lListeValeursSuivante[lNoeudSuivant]);
                    ValeurNoeudParCouche[lCouche + 1][lNoeudSuivant] = lListeValeursSuivante[lNoeudSuivant];
                }

                lListeValeursActuelles.Clear();
                lListeValeursSuivante.ForEach(x => lListeValeursActuelles.Add(x));
                lListeValeursSuivante.Clear();
            }

            return lListeValeursActuelles;
        }
        #endregion

        #region [Fonctions Activation]
        private float Sigmoid(float pValeur)
        {
            return 1f / (1f + (float)Math.Exp(-pValeur));
        }

        private float DeriveSigmoid(float pValeurSigmoid)
        {
            return pValeurSigmoid * (1 - pValeurSigmoid);
        }
        #endregion
    }
}
