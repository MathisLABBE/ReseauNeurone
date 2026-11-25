using AI_SupervisedLearning.CreationReseauNeuronal;
using AI_SupervisedLearning.ReseauNeuronalMetier;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace AI_SupervisedLearning
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        #region [Champ]

        public List<int> ListeCreatrice;

        #endregion


        #region [Attribut]

        private MetierReseauNeuronal? _reseauNeuronal;
        public MetierReseauNeuronal? ReseauNeuronal
        {
            get => _reseauNeuronal;
            set
            {
                if (_reseauNeuronal != value)
                {
                    _reseauNeuronal = value;
                    OnPropertyChanged();
                }
            }
        }

        public string TexteCreationReseauNeuronal { get; set; }

        public int NombreRepetitions { get; set; }

        private bool _estApprentissageEnCours;
        public bool EstApprentissageEnCours
        {
            get => _estApprentissageEnCours;
            set
            {
                if (_estApprentissageEnCours != value)
                {
                    _estApprentissageEnCours = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _progressionApprentissage;
        public int ProgressionApprentissage
        {
            get => _progressionApprentissage;
            set
            {
                if (_progressionApprentissage != value)
                {
                    _progressionApprentissage = value;
                    OnPropertyChanged();
                }
            }
        }

        #endregion


        #region [Constructeur - Initialisation]

        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;

            ListeCreatrice = [];
            TexteCreationReseauNeuronal = "1;5;5;1";

            CreerAffichageReseauNeuronal();
        }

        private void InitialiserReseauNeuronal()
        {
            ReseauNeuronal = CreateurReseauNeuronal.CreerReseauNeuronal(ListeCreatrice);
        }

        #endregion


        #region [Creer]

        private void BtnCreerReseau_Click(object sender, RoutedEventArgs e)
        {
            CreerAffichageReseauNeuronal();
        }

        private void TBox_CreerReseau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter)
            {
                return;
            }

            CreerAffichageReseauNeuronal();
        }

        private void CreerAffichageReseauNeuronal()
        {
            ConvertirTexteCreationReseauNeuronalEnListeCreatrice();

            InitialiserReseauNeuronal();
        }

        private void ConvertirTexteCreationReseauNeuronalEnListeCreatrice()
        {
            List<int> lListeCreatrice = [];

            string[] lParties = TexteCreationReseauNeuronal
                .Split(';')
                .Select(x => x.Trim())
                .ToArray();

            foreach (string lPartie in lParties)
            {
                if (int.TryParse(lPartie.Trim(), out int lNombreNoeuds))
                {
                    lListeCreatrice.Add(lNombreNoeuds);
                }
                else
                {
                    MessageBox.Show($"La partie '{lPartie}' n'est pas un nombre valide.", "Erreur de format", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            ListeCreatrice = lListeCreatrice;
        }

        #endregion


        public static List<(List<double> Entrees, List<double> SortiesAttendues)> GenererDonneesTest()
        {
            List<(List<double> Entrees, List<double> SortiesAttendues)> lDonnees = [];

            Random lRandom = new Random();

            for (int i = 0; i < 1000; i++)
            {
                double lEntree = lRandom.NextDouble(); // Valeur entre 0 et 1

                double lSortieAttendue = lEntree; // L'IA doit apprendre à recopier l'entrée

                lDonnees.Add((
                    new List<double> { lEntree },
                    new List<double> { lSortieAttendue }
                ));
            }

            return lDonnees;
        }

        private async void BtnLancerApprentissage_Click(object sender, RoutedEventArgs e)
        {
            BtnLancerApprentissage.IsEnabled = false;

            try
            {
                await LancerApprentissageAsync(1000);

                MessageBox.Show("Apprentissage terminé.", "IA", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            finally
            {
                BtnLancerApprentissage.IsEnabled = true;
            }
        }

        private async Task LancerApprentissageAsync(int pNombreBoucles)
        {
            if (ReseauNeuronal == null)
            {
                return;
            }

            EstApprentissageEnCours = true;
            ProgressionApprentissage = 0;

            List<(List<double> Entrees, List<double> SortiesAttendues)> lDonnees = GenererDonneesTest();

            for (int lNumBoucle = 0; lNumBoucle < pNombreBoucles; lNumBoucle++)
            {
                foreach ((List<double> Entrees, List<double> SortiesAttendues) lDonnee in lDonnees)
                {
                    AppliquerEntrees(lDonnee.Entrees);

                    ReseauNeuronal.FeedForward();

                    ReseauNeuronal.BackPropagation(lDonnee.SortiesAttendues);
                }

                ProgressionApprentissage = (lNumBoucle + 1) * 100 / pNombreBoucles;
                
                if (lNumBoucle % 10 == 0)
                {
                    await Dispatcher.Yield(DispatcherPriority.Render);
                }
            }

            EstApprentissageEnCours = false;
        }

        private void AppliquerEntrees(List<double> pEntrees)
        {
            if (pEntrees.Count != ReseauNeuronal.Couches[0].Noeuds.Count)
            {
                throw new InvalidOperationException("Le nombre d'entrées ne correspond pas au nombre de noeuds de la couche d'entrée.");
            }

            for (int lNumNoeud = 0; lNumNoeud < pEntrees.Count; lNumNoeud++)
            {
                ReseauNeuronal.Couches[0].Noeuds[lNumNoeud].Valeur = pEntrees[lNumNoeud];
            }
        }

        #region [INotifyPropertyChanged]

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? pNomPropriete = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(pNomPropriete));
        }

        #endregion
    }
}