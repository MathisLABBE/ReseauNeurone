using System.Collections.ObjectModel;

namespace AI_SupervisedLearning.ReseauNeuronalMetier
{
    public class MetierCouche
    {
        #region [Attribut]

        public ObservableCollection<MetierNoeud> Noeuds { get; set; }

        #endregion


        #region [Constructeur - Initialisation]

        public MetierCouche()
        {
            Noeuds = [];
        }

        public MetierCouche(ObservableCollection<MetierNoeud> pNoeuds)
        {
            Noeuds = pNoeuds;
        }

        #endregion
    }
}