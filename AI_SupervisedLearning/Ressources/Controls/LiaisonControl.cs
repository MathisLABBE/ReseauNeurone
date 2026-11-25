using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace AI_SupervisedLearning.Ressources.Controls
{
    public class LiaisonControl : UserControl
    {
        public LiaisonControl(Point pPointDepart, Point pPointArrivee)
        {
            IsHitTestVisible = false;

            double lMarge = 4;

            double lMinX = Math.Min(pPointDepart.X, pPointArrivee.X) - lMarge;
            double lMinY = Math.Min(pPointDepart.Y, pPointArrivee.Y) - lMarge;

            double lMaxX = Math.Max(pPointDepart.X, pPointArrivee.X) + lMarge;
            double lMaxY = Math.Max(pPointDepart.Y, pPointArrivee.Y) + lMarge;

            Width = lMaxX - lMinX;
            Height = lMaxY - lMinY;

            Canvas.SetLeft(this, lMinX);
            Canvas.SetTop(this, lMinY);

            Line lLine = new()
            {
                X1 = pPointDepart.X - lMinX,
                Y1 = pPointDepart.Y - lMinY,

                X2 = pPointArrivee.X - lMinX,
                Y2 = pPointArrivee.Y - lMinY,

                Stroke = new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString("#334155")),

                StrokeThickness = 2
            };

            Content = lLine;
        }
    }
}