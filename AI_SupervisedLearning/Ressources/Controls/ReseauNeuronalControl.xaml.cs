using AI_SupervisedLearning.ReseauNeuronalMetier;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AI_SupervisedLearning.Ressources.Controls
{
    public partial class ReseauNeuronalControl : UserControl
    {
        #region [Champs]

        private const double TailleNoeud = 50;
        private const double EspacementX = 200;
        private const double EspacementY = 90;

        #endregion


        #region [DependencyProperties]

        public static readonly DependencyProperty ReseauNeuronalProperty =
            DependencyProperty.Register(
                nameof(ReseauNeuronal),
                typeof(MetierReseauNeuronal),
                typeof(ReseauNeuronalControl),
                new PropertyMetadata(null, OnReseauNeuronalChanged));

        public MetierReseauNeuronal? ReseauNeuronal
        {
            get => (MetierReseauNeuronal?)GetValue(ReseauNeuronalProperty);
            set => SetValue(ReseauNeuronalProperty, value);
        }

        #endregion


        #region [Constructeurs - Initialisations]

        public ReseauNeuronalControl()
        {
            InitializeComponent();
        }

        #endregion


        #region [Events]

        private static void OnReseauNeuronalChanged(
            DependencyObject pDependencyObject,
            DependencyPropertyChangedEventArgs pEventArgs)
        {
            if (pDependencyObject is not ReseauNeuronalControl lControl)
            {
                return;
            }

            lControl.AfficherReseauNeuronal();
        }

        private void CanvasConteneur_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            CentrerCanvasReseauNeuronal();
        }

        #endregion


        #region [Affichage]

        private void AfficherReseauNeuronal()
        {
            CanvasReseauNeuronal.Children.Clear();

            if (ReseauNeuronal == null)
            {
                return;
            }

            if (ReseauNeuronal.Couches == null || ReseauNeuronal.Couches.Count == 0)
            {
                return;
            }

            CalculerTailleCanvasReseauNeuronal();

            AfficherLiaisons();
            AfficherNoeuds();

            CentrerCanvasReseauNeuronal();
        }

        private void AfficherLiaisons()
        {
            if (ReseauNeuronal == null)
            {
                return;
            }

            for (int lNumCouche = 0; lNumCouche < ReseauNeuronal.Couches.Count - 1; lNumCouche++)
            {
                int lNombreNoeudsCoucheEntree =
                    ReseauNeuronal.Couches[lNumCouche].Noeuds.Count;

                int lNombreNoeudsCoucheSortie =
                    ReseauNeuronal.Couches[lNumCouche + 1].Noeuds.Count;

                for (int lNumNoeudEntree = 0; lNumNoeudEntree < lNombreNoeudsCoucheEntree; lNumNoeudEntree++)
                {
                    for (int lNumNoeudSortie = 0; lNumNoeudSortie < lNombreNoeudsCoucheSortie; lNumNoeudSortie++)
                    {
                        Point lPositionNoeudEntree = CalculerPositionNoeud(
                            lNumCouche,
                            lNumNoeudEntree,
                            lNombreNoeudsCoucheEntree
                        );

                        Point lPositionNoeudSortie = CalculerPositionNoeud(
                            lNumCouche + 1,
                            lNumNoeudSortie,
                            lNombreNoeudsCoucheSortie
                        );

                        Point lPointDepart = new(
                            lPositionNoeudEntree.X + TailleNoeud,
                            lPositionNoeudEntree.Y + TailleNoeud / 2
                        );

                        Point lPointArrivee = new(
                            lPositionNoeudSortie.X,
                            lPositionNoeudSortie.Y + TailleNoeud / 2
                        );

                        LiaisonControl lLiaison = new(
                            lPointDepart,
                            lPointArrivee
                        );

                        CanvasReseauNeuronal.Children.Add(lLiaison);
                    }
                }
            }
        }

        private void AfficherNoeuds()
        {
            if (ReseauNeuronal == null)
            {
                return;
            }

            for (int lNumCouche = 0; lNumCouche < ReseauNeuronal.Couches.Count; lNumCouche++)
            {
                int lNombreNoeudsCouche =
                    ReseauNeuronal.Couches[lNumCouche].Noeuds.Count;

                for (int lNumNoeud = 0; lNumNoeud < lNombreNoeudsCouche; lNumNoeud++)
                {
                    MetierNoeud lNoeud =
                        ReseauNeuronal.Couches[lNumCouche].Noeuds[lNumNoeud];

                    Point lPositionNoeud = CalculerPositionNoeud(
                        lNumCouche,
                        lNumNoeud,
                        lNombreNoeudsCouche
                    );

                    NoeudControl lNoeudControl = new(lNoeud)
                    {
                        Width = TailleNoeud,
                        Height = TailleNoeud
                    };

                    Canvas.SetLeft(lNoeudControl, lPositionNoeud.X);
                    Canvas.SetTop(lNoeudControl, lPositionNoeud.Y);

                    CanvasReseauNeuronal.Children.Add(lNoeudControl);
                }
            }
        }

        public void Rafraichir()
        {
            AfficherReseauNeuronal();
        }


        #region [Calculs]

        private void CalculerTailleCanvasReseauNeuronal()
        {
            if (ReseauNeuronal == null)
            {
                return;
            }

            int lNombreCouches = ReseauNeuronal.Couches.Count;

            int lNombreNoeudsMax = ReseauNeuronal.Couches
                .Max(x => x.Noeuds.Count);

            CanvasReseauNeuronal.Width =
                TailleNoeud + (lNombreCouches - 1) * EspacementX;

            CanvasReseauNeuronal.Height =
                TailleNoeud + (lNombreNoeudsMax - 1) * EspacementY;
        }

        private Point CalculerPositionNoeud(
            int pNumCouche,
            int pNumNoeud,
            int pNombreNoeudsCouche)
        {
            double lPositionX = pNumCouche * EspacementX;

            double lHauteurCouche =
                TailleNoeud + (pNombreNoeudsCouche - 1) * EspacementY;

            double lMargeHaut =
                (CanvasReseauNeuronal.Height - lHauteurCouche) / 2;

            double lPositionY =
                lMargeHaut + pNumNoeud * EspacementY;

            return new Point(lPositionX, lPositionY);
        }

        #endregion


        #region [Centrage]

        private void CentrerCanvasReseauNeuronal()
        {
            if (CanvasConteneur.ActualWidth <= 0 || CanvasConteneur.ActualHeight <= 0)
            {
                return;
            }

            double lPositionX =
                (CanvasConteneur.ActualWidth - CanvasReseauNeuronal.Width) / 2;

            double lPositionY =
                (CanvasConteneur.ActualHeight - CanvasReseauNeuronal.Height) / 2;

            Canvas.SetLeft(CanvasReseauNeuronal, lPositionX);
            Canvas.SetTop(CanvasReseauNeuronal, lPositionY);
        }

        #endregion

        #endregion
    }
}