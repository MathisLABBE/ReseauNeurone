using System.Windows;
using System.Windows.Controls;

namespace AI_SupervisedLearning.Ressources.Controls
{
    public class BoutonArrondi : Button
    {
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(
                nameof(CornerRadius),
                typeof(CornerRadius),
                typeof(BoutonArrondi),
                new PropertyMetadata(new CornerRadius(0))
            );

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }
    }
}