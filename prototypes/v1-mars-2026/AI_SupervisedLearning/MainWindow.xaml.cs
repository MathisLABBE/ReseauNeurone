using System.Windows;

namespace AI_SupervisedLearning
{
    public partial class MainWindow : Window
    {
        #region [Attributs]
        // Length 0 => Nombre de noeuds de la couche actuelle
        // Length 1 => Nombre de noeuds de la couche suivante
        List<float[,]> PoidsParCouche = new List<float[,]>();
        List<float[]> BiaisParCouche = new List<float[]>();

        List<float[]> ValeurNoeudParCouche = new List<float[]>();

        int NbCouches => PoidsParCouche.Count + 1;

        float CoefApprentissage = 0.1f;

        Random Random = new Random();

        private List<(float[] Entree, float[] SortieVoulue)> DonneesEntrainement = new();
        #endregion

        #region [Initialisation]
        public MainWindow()
        {
            InitializeComponent();
            InitialiserReseau();
            InitialiserDonnees();
        }

        private void InitialiserReseau()
        {
            BiaisParCouche.Clear();
            PoidsParCouche.Clear();

            float[] lCoucheBiaisCouche1 =
            {
                (float)(Random.NextDouble() * 2 - 1),
                (float)(Random.NextDouble() * 2 - 1)
            };

            float[] lCoucheBiaisCouche2 =
            {
                (float)(Random.NextDouble() * 2 - 1),
                (float)(Random.NextDouble() * 2 - 1),
                (float)(Random.NextDouble() * 2 - 1)
            };

            float[] lCoucheBiaisSortie =
            {
                (float)(Random.NextDouble() * 2 - 1),
                (float)(Random.NextDouble() * 2 - 1)
            };

            BiaisParCouche.Add(lCoucheBiaisCouche1);
            BiaisParCouche.Add(lCoucheBiaisCouche2);
            BiaisParCouche.Add(lCoucheBiaisSortie);

            float[,] lEntreeEtCouche1 =
            {
                { (float)(Random.NextDouble() * 2 - 1), (float)(Random.NextDouble() * 2 - 1) }
            };

            float[,] lCouche1EtCouche2 =
            {
                { (float)(Random.NextDouble() * 2 - 1), (float)(Random.NextDouble() * 2 - 1), (float)(Random.NextDouble() * 2 - 1) },
                { (float)(Random.NextDouble() * 2 - 1), (float)(Random.NextDouble() * 2 - 1), (float)(Random.NextDouble() * 2 - 1) }
            };

            float[,] lCouche2EtSortie =
            {
                { (float)(Random.NextDouble() * 2 - 1), (float)(Random.NextDouble() * 2 - 1) },
                { (float)(Random.NextDouble() * 2 - 1), (float)(Random.NextDouble() * 2 - 1) },
                { (float)(Random.NextDouble() * 2 - 1), (float)(Random.NextDouble() * 2 - 1) }
            };

            PoidsParCouche.Add(lEntreeEtCouche1);
            PoidsParCouche.Add(lCouche1EtCouche2);
            PoidsParCouche.Add(lCouche2EtSortie);
        }

        private void InitialiserDonnees()
        {
            DonneesEntrainement.Clear();

            for (int i = 0; i < 1000; i++)
            {
                float x = (float)Random.NextDouble();

                float[] sortie;
                if (x < 0.5f)
                    sortie = new float[] { 1f, 0f };
                else
                    sortie = new float[] { 0f, 1f };

                DonneesEntrainement.Add((new float[] { x }, sortie));
            }
            for (int i = 0; i < 1000; i++)
            {
                DonneesEntrainement.Add((new float[] { 0.5f }, new float[] { 0f, 1f }));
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

        private void Backward(float[] pValeursSorties, float[] pValeursVoulues)
        {
            int lNbNoeudsSortie = PoidsParCouche.Last().GetLength(1);

            float[] lListeErreursSorties = new float[lNbNoeudsSortie];
            for (int lNoeudSortie = 0; lNoeudSortie < lNbNoeudsSortie; lNoeudSortie++)
            {
                lListeErreursSorties[lNoeudSortie] = pValeursVoulues[lNoeudSortie] - pValeursSorties[lNoeudSortie];
            }

            List<float[]> lListeDeltasParCouche = new List<float[]>();
            float[] lListeDeltaActuels = new float[lNbNoeudsSortie];

            for (int lNoeudSortie = 0; lNoeudSortie < lNbNoeudsSortie; lNoeudSortie++)
            {
                lListeDeltaActuels[lNoeudSortie] = lListeErreursSorties[lNoeudSortie] * DeriveSigmoid(pValeursSorties[lNoeudSortie]);
            }

            lListeDeltasParCouche.Add(lListeDeltaActuels);

            for (int lCouche = NbCouches - 1; lCouche > 1; lCouche--)
            {
                float[] lListeDeltasPrecedents = new float[PoidsParCouche[lCouche - 1].GetLength(0)];

                for (int lNoeudPrecedent = 0; lNoeudPrecedent < PoidsParCouche[lCouche - 1].GetLength(0); lNoeudPrecedent++)
                {
                    for (int lNoeudActuel = 0; lNoeudActuel < PoidsParCouche[lCouche - 1].GetLength(1); lNoeudActuel++)
                    {
                        lListeDeltasPrecedents[lNoeudPrecedent] +=
                            PoidsParCouche[lCouche - 1][lNoeudPrecedent, lNoeudActuel] *
                            lListeDeltaActuels[lNoeudActuel];
                    }

                    lListeDeltasPrecedents[lNoeudPrecedent] *=
                        DeriveSigmoid(ValeurNoeudParCouche[lCouche - 1][lNoeudPrecedent]);
                }

                lListeDeltaActuels = lListeDeltasPrecedents;
                lListeDeltasParCouche.Insert(0, lListeDeltaActuels);
            }

            for (int lCouche = 0; lCouche < NbCouches - 1; lCouche++)
            {
                for (int lNoeudSuivant = 0; lNoeudSuivant < PoidsParCouche[lCouche].GetLength(1); lNoeudSuivant++)
                {
                    BiaisParCouche[lCouche][lNoeudSuivant] +=
                        CoefApprentissage * lListeDeltasParCouche[lCouche][lNoeudSuivant];

                    for (int lNoeudActuel = 0; lNoeudActuel < PoidsParCouche[lCouche].GetLength(0); lNoeudActuel++)
                    {
                        PoidsParCouche[lCouche][lNoeudActuel, lNoeudSuivant] +=
                            CoefApprentissage *
                            ValeurNoeudParCouche[lCouche][lNoeudActuel] *
                            lListeDeltasParCouche[lCouche][lNoeudSuivant];
                    }
                }
            }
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

        #region [Affichage]
        private void AjouterLog(string pTexte)
        {
            TxtLogs.AppendText(pTexte + Environment.NewLine);
            TxtLogs.ScrollToEnd();
        }

        private void AfficherTest(float pValeurEntree)
        {
            List<float> lResultat = Forward(new float[] { pValeurEntree });

            TxtTests.AppendText($"Entrée : {pValeurEntree}" + Environment.NewLine);
            TxtTests.AppendText($"Sortie 1 : {lResultat[0]:0.0000}" + Environment.NewLine);
            TxtTests.AppendText($"Sortie 2 : {lResultat[1]:0.0000}" + Environment.NewLine);
            TxtTests.AppendText("--------------------------------" + Environment.NewLine);
            TxtTests.ScrollToEnd();
        }
        #endregion

        #region [Entrainement]
        private async void BtnEntrainer_Click(object sender, RoutedEventArgs e)
        {
            TxtLogs.Clear();
            TxtTests.Clear();

            TxtEtat.Text = "En cours...";
            AjouterLog("Début de l'entraînement...");

            await EntrainerAsync(DonneesEntrainement, 100000);

            TxtEtat.Text = "Terminé";
            AjouterLog("Entraînement terminé.");
        }

        private async Task EntrainerAsync(List<(float[] Entree, float[] SortieVoulue)> pDonneesEntrainement, int pNbIterations)
        {
            await Task.Run(() =>
            {
                for (int lIteration = 0; lIteration < pNbIterations; lIteration++)
                {
                    float lErreurTotale = 0f;

                    foreach (var lExemple in pDonneesEntrainement)
                    {
                        List<float> lSortieCalculee = Forward(lExemple.Entree);
                        Backward(lSortieCalculee.ToArray(), lExemple.SortieVoulue);

                        for (int i = 0; i < lSortieCalculee.Count; i++)
                        {
                            float lErreur = lExemple.SortieVoulue[i] - lSortieCalculee[i];
                            lErreurTotale += lErreur * lErreur;
                        }
                    }

                    if (lIteration % 100 == 0)
                    {
                        Dispatcher.Invoke(() =>
                        {
                            TxtIteration.Text = lIteration.ToString();
                            TxtErreur.Text = lErreurTotale.ToString("0.0000");
                            AjouterLog($"Itération {lIteration} - Erreur totale : {lErreurTotale:0.0000}");
                        });
                    }
                }
            });
        }

        private void BtnTester_Click(object sender, RoutedEventArgs e)
        {
            TxtTests.Clear();

            AfficherTest(0f);
            AfficherTest(0.2f);
            AfficherTest(0.49f);
            AfficherTest(0.5f);
            AfficherTest(0.8f);
            AfficherTest(1f);
        }
        #endregion
    }
}