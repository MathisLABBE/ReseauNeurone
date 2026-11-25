using System.Collections.ObjectModel;

namespace AI_SupervisedLearning.ReseauNeuronalMetier
{
    public class MetierLiaisonCouches
    {
        #region [Attribut]
        
        public ObservableCollection<ObservableCollection<double>> Poids { get; set; }

        #endregion


        #region [Constructeur - Initialisation]
        
        public MetierLiaisonCouches()
        {
            Poids = [];
        }

        public MetierLiaisonCouches(ObservableCollection<ObservableCollection<double>> pPoids)
        {
            Poids = pPoids;
        }

        #endregion
    }
}