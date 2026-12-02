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

namespace SearchLab
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Bàn phím", Price = 350000m, Stock = 10 },
            new Product { Id = 2, Name = "Chuột", Price = 180000m, Stock = 20 },
            new Product { Id = 3, Name = "Màn hình", Price = 2900000m, Stock = 0 }
        };

        public MainWindow()
        {
            InitializeComponent();
            ProductsGrid.ItemsSource = _products;
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string keyword = SearchBox.Text.Trim();

            List<Product> results = keyword.Length == 0
                ? _products
                : _products
                    .Where(product => product.Name.Contains(
                        keyword, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            ProductsGrid.ItemsSource = results;
            StatusText.Text = $"Tìm thấy {results.Count} sản phẩm.";
        }
    }
}