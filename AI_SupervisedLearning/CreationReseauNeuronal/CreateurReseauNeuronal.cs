using AI_SupervisedLearning.ReseauNeuronalMetier;
using System.Collections.ObjectModel;

namespace AI_SupervisedLearning.CreationReseauNeuronal
{
    public static class CreateurReseauNeuronal
    {
        public static MetierReseauNeuronal CreerReseauNeuronal(List<int> pListeCreatrice)
        {
            int lNombreCouches = pListeCreatrice.Count;
            int lNombreLiaisonsCouches = lNombreCouches - 1;

            MetierReseauNeuronal lReseauNeuronal = new();

            lReseauNeuronal.LiaisonsCouches = CreerLiaisonsCouches(pListeCreatrice);

            lReseauNeuronal.Couches = CreerCouches(pListeCreatrice);

            return lReseauNeuronal;
        }

        private static ObservableCollection<MetierLiaisonCouches> CreerLiaisonsCouches(List<int> pListeCreatrice)
        {
            int lNombreCouches = pListeCreatrice.Count;
            int lNombreLiaisonsCouches = lNombreCouches - 1;

            ObservableCollection<MetierLiaisonCouches> lLiaisonsCouches = [];

            for (int lCouche = 0;  lCouche < lNombreLiaisonsCouches; lCouche++)
            {
                int lNombreNoeudsDansCoucheEntree = pListeCreatrice[lCouche];
                int lNombreNoeudsDansCoucheSortie = pListeCreatrice[lCouche + 1];

                MetierLiaisonCouches lLiaisonCouche = new();

                for (int lNumNoeudEntree = 0; lNumNoeudEntree < lNombreNoeudsDansCoucheEntree; lNumNoeudEntree++)
                {
                    lLiaisonCouche.Poids.Add([]);

                    for (int lNumNoeudSortie = 0; lNumNoeudSortie < lNombreNoeudsDansCoucheSortie; lNumNoeudSortie++)
                    {
                        lLiaisonCouche.Poids[lNumNoeudEntree].Add(DonnerValeurAleatoire());
                    }
                }

                lLiaisonsCouches.Add(lLiaisonCouche);
            }

            return lLiaisonsCouches;
        }

        private static ObservableCollection<MetierCouche> CreerCouches(List<int> pListeCreatrice)
        {
            int lNombreCouches = pListeCreatrice.Count;

            ObservableCollection<MetierCouche> lCouches = [];

            for (int lNumCouche = 0; lNumCouche < lNombreCouches; lNumCouche++)
            {
                int lNombreNoeudsDansCouche = pListeCreatrice[lNumCouche];

                MetierCouche lCouche = new();

                for (int lNumNoeud = 0; lNumNoeud < lNombreNoeudsDansCouche; lNumNoeud++)
                {
                    lCouche.Noeuds.Add(new(0, DonnerValeurAleatoire(), 0));
                }
                lCouches.Add(lCouche);
            }

            return lCouches;
        }

        private static double DonnerValeurAleatoire()
        {
            Random lRandom = new Random();
            return lRandom.NextDouble() * 2 - 1;
        }
    }
}