using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Lab_3.Figures;

namespace Lab_3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnColorChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorBox.SelectedItem is not ComboBoxItem item) return;
            var color = (Color)ColorConverter.ConvertFromString(item.Tag.ToString())!;
            Canvas.Children.Clear();

            double left = 30;
            foreach (var factory in new ShapeFactory[]
            {
                new CircleFactory(color),
                new SquareFactory(color),
                new TriangleFactory(color)
            })
            {
                var shape = factory.CreateShape();
                Canvas.SetLeft(shape, left);
                Canvas.SetTop(shape, 70);
                Canvas.Children.Add(shape);
                left += 80;


            }

        }
    }
}