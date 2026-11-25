using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AI_SupervisedLearning.ReseauNeuronalMetier
{
    public class MetierReseauNeuronal : INotifyPropertyChanged
    {
        #region [Champ]

        private const double TAUX_APPRENTISSAGE = 0.1;

        #endregion


        #region [Attribut]

        public ObservableCollection<MetierLiaisonCouches> LiaisonsCouches { get; set; }

        public ObservableCollection<MetierCouche> Couches { get; set; }

        #endregion


        #region [Constructeur - Initialisation]

        public MetierReseauNeuronal()
        {
            LiaisonsCouches = [];
            Couches = [];
        }

        public MetierReseauNeuronal(ObservableCollection<MetierLiaisonCouches> pLiaisonsCouche, ObservableCollection<MetierCouche> pCouches)
        {
            LiaisonsCouches = pLiaisonsCouche;
            Couches = pCouches;
        }

        #endregion


        #region [FeedForward]

        public void FeedForward()
        {
            int lNombreCouches = Couches.Count;

            // Couches
            for (int lNumCouche = 1; lNumCouche < lNombreCouches; lNumCouche++)
            {
                int lNumCouchePrecedente = lNumCouche - 1;
                int lNombreNoeuds = Couches[lNumCouche].Noeuds.Count;
                int lNombreNoeudsPrecedente = Couches[lNumCouchePrecedente].Noeuds.Count;

                // Noeuds
                for (int lNumNoeud = 0; lNumNoeud < lNombreNoeuds; lNumNoeud++)
                {
                    double lValeurNoeud = 0;

                    // Calcule du poids
                    for (int lNumNoeudPrecedent = 0; lNumNoeudPrecedent < lNombreNoeudsPrecedente; lNumNoeudPrecedent++)
                    {
                        lValeurNoeud += Couches[lNumCouchePrecedente].Noeuds[lNumNoeudPrecedent].Valeur * LiaisonsCouches[lNumCouchePrecedente].Poids[lNumNoeudPrecedent][lNumNoeud];
                    }

                    // Calcul du biais
                    lValeurNoeud += Couches[lNumCouche].Noeuds[lNumNoeud].Biais;

                    // Activation
                    lValeurNoeud = Activation(lValeurNoeud);

                    Couches[lNumCouche].Noeuds[lNumNoeud].Valeur = lValeurNoeud;
                }
            }
        }

        #endregion


        #region [BackPropagation]

        public void BackPropagation(List<double> pSortiesAttendus)
        {
            CalculerDelta(pSortiesAttendus);

            int lNombreCouches = Couches.Count;
            // Couches
            for (int lNumCouche = lNombreCouches - 1; lNumCouche > 0; lNumCouche--)
            {
                int lNumCouchePrecedente = lNumCouche - 1;
                int lNombreNoeuds = Couches[lNumCouche].Noeuds.Count;
                int lNombreNoeudsPrecedente = Couches[lNumCouchePrecedente].Noeuds.Count;

                // Noeuds
                for (int lNumNoeud = 0; lNumNoeud < lNombreNoeuds; lNumNoeud++)
                {
                    double lDelta = Couches[lNumCouche].Noeuds[lNumNoeud].Delta;

                    for (int lNumNoeudPrecedent = 0; lNumNoeudPrecedent < lNombreNoeudsPrecedente; lNumNoeudPrecedent++)
                    {
                        double lGradient = Gradient(
                            lDelta,
                            Couches[lNumCouchePrecedente].Noeuds[lNumNoeudPrecedent].Valeur
                        );

                        // Change Poids
                        LiaisonsCouches[lNumCouchePrecedente].Poids[lNumNoeudPrecedent][lNumNoeud] -= TAUX_APPRENTISSAGE * lGradient;
                    }

                    // Change Biais
                    Couches[lNumCouche].Noeuds[lNumNoeud].Biais -= TAUX_APPRENTISSAGE * lDelta;
                }
            }
        }

        private void CalculerDelta(List<double> pSortiesAttendus)
        {
            // Couche de sortie
            int lNombreCouche = Couches.Count;
            int lNombreNoeudsSortie = Couches.Last().Noeuds.Count;

            // Noeuds
            for (int lNumNoeud = 0; lNumNoeud < lNombreNoeudsSortie; lNumNoeud++)
            {
                double lErreur = Couches.Last().Noeuds[lNumNoeud].Valeur - pSortiesAttendus[lNumNoeud];

                double lDelta = Delta(
                    lErreur,
                    DeriveeActivation(
                        Couches.Last().Noeuds[lNumNoeud].Valeur)
                    );

                Couches.Last().Noeuds[lNumNoeud].Delta = lDelta;
            }

            // Autres couches
            // Couches
            for (int lNumCouche = lNombreCouche - 2; lNumCouche > 0; lNumCouche--)
            {
                int lNumCoucheSuivante = lNumCouche + 1;

                //Noeuds
                for (int lNumNoeud = 0; lNumNoeud < Couches[lNumCouche].Noeuds.Count; lNumNoeud++)
                {
                    double lDelta = 0;

                    for (int lNumNoeudSuivant = 0; lNumNoeudSuivant < Couches[lNumCoucheSuivante].Noeuds.Count; lNumNoeudSuivant++)
                    {
                        lDelta += LiaisonsCouches[lNumCouche].Poids[lNumNoeud][lNumNoeudSuivant] * Couches[lNumCoucheSuivante].Noeuds[lNumNoeudSuivant].Delta;
                    }

                    lDelta *= DeriveeActivation(Couches[lNumCouche].Noeuds[lNumNoeud].Valeur);

                    Couches[lNumCouche].Noeuds[lNumNoeud].Delta = lDelta;
                }
            }
        }

        #endregion


        #region [Activation]

        private static double Activation(double pValeur)
        {
            return Sigmoid(pValeur);
        }

        private static double Sigmoid(double pValeur)
        {
            return 1 / (1 + Math.Exp(-pValeur));
        }

        private static double DeriveeActivation(double pValeur)
        {
            return DeriveSigmoid(pValeur);
        }

        private static double DeriveSigmoid(double pValeur)
        {
            return pValeur * (1 - pValeur);
        }

        private static double Delta(double pErreur, double pDeriveeActivation)
        {
            return pErreur * pDeriveeActivation;
        }

        private static double Gradient(double pDelta, double pValeurNoeudPrecedent)
        {
            return pDelta * pValeurNoeudPrecedent;
        }

        #endregion


        #region [INotifyPropertyChanged]

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? pNomPropriete = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(pNomPropriete));
        }

        #endregion
    }
}