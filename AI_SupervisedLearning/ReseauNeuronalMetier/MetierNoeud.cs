using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AI_SupervisedLearning.ReseauNeuronalMetier
{
    public class MetierNoeud : INotifyPropertyChanged
    {
        #region [Attribut]

        private double _valeur;
        public double Valeur
        {
            get => _valeur;
            set
            {
                if (_valeur != value)
                {
                    _valeur = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _biais;
        public double Biais
        {
            get => _biais;
            set
            {
                if (_biais != value)
                {
                    _biais = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _delta;
        public double Delta
        {
            get => _delta;
            set
            {
                if (_delta != value)
                {
                    _delta = value;
                    OnPropertyChanged();
                }
            }
        }

        #endregion


        #region [Contructeur - Initialisation]

        public MetierNoeud()
        {
            Valeur = 0;
            Biais = 0;
            Delta = 0;
        }

        public MetierNoeud(double pValeur, double pBiais, double pDelta)
        {
            Valeur = pValeur;
            Biais = pBiais;
            Delta = pDelta;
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