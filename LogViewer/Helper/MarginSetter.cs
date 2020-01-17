using System.Windows;
using System.Windows.Controls;

namespace LogViewer.Helper
{
    /// <summary>
    /// Helper class based on following blog post
    /// http://blogs.microsoft.co.il/eladkatz/2011/05/29/what-is-the-easiest-way-to-set-spacing-between-items-in-stackpanel/
    /// </summary>
    public class MarginSetter
    {
        public static Thickness GetMargin(DependencyObject obj)
        {
            return (Thickness)obj.GetValue(MarginProperty);
        }

        public static void SetMargin(DependencyObject obj, Thickness value)
        {
            obj.SetValue(MarginProperty, value);
        }

        // Using a DependencyProperty as the backing store for Margin.
        // This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MarginProperty =
            DependencyProperty.RegisterAttached("Margin",
                                                typeof(Thickness),
                                                typeof(MarginSetter),
                                                new UIPropertyMetadata(new Thickness(),
                                                MarginChangedCallback));

        public static void MarginChangedCallback(object sender, DependencyPropertyChangedEventArgs e)
        {
            // Make sure this is put on a panel
            if (!(sender is Panel panel)) return;

            panel.Loaded -= new RoutedEventHandler(Panel_Loaded);
            panel.Loaded += new RoutedEventHandler(Panel_Loaded);
        }

        static void Panel_Loaded(object sender, RoutedEventArgs e)
        {
            Panel panel = sender as Panel;

            // Go over the children and set margin for them:
            foreach (var child in panel.Children)
            {
                if (!(child is FrameworkElement fe)) continue;

                fe.Margin = MarginSetter.GetMargin(panel);
            }
        }


    }
}
