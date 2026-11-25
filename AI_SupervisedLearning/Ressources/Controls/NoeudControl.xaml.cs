using AI_SupervisedLearning.ReseauNeuronalMetier;
using System.Windows.Controls;

namespace AI_SupervisedLearning.Ressources.Controls
{
    public partial class NoeudControl : UserControl
    {
        public NoeudControl(MetierNoeud pNoeud)
        {
            InitializeComponent();
            DataContext = pNoeud;
        }
    }
}
