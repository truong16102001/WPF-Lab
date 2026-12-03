using Microsoft.Data.SqlClient;
using System;
using System.Diagnostics;
using System.Globalization;
using System.Windows;

namespace SearchLab
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ProductRepository _repository = new(@"Data Source=.\SQLEXPRESS;Initial Catalog=SearchLabDb;Integrated Security=True;TrustServerCertificate=True");

        /// <summary>Nạp XAML và khởi tạo các control.</summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>Tìm sản phẩm theo từ khóa và hiển thị số kết quả.</summary>
        //private void Search_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        StatusText.Text = $"Tìm thấy {ReloadProducts()} sản phẩm.";
        //    }
        //    catch (SqlException ex)
        //    {
        //        Debug.WriteLine(ex);
        //        StatusText.Text = "Không tìm được sản phẩm. Hãy kiểm tra kết nối và thử lại.";
        //    }
        //}

        /// <summary>Tìm sản phẩm bất đồng bộ và cập nhật lưới khi có kết quả.</summary>
        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            string keyword = SearchBox.Text.Trim();

            SearchButton.IsEnabled = false;
            StatusText.Text = "Đang tìm...";

            try
            {
                var products = await _repository.SearchAsync(keyword);

                ProductsGrid.ItemsSource = products;
                StatusText.Text = $"Tìm thấy {products.Count} sản phẩm.";
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex);
                StatusText.Text = "Tìm kiếm thất bại. Hãy thử lại.";
            }
            finally
            {
                SearchButton.IsEnabled = true;
            }
        }

        /// <summary>Đếm sản phẩm trong cả bảng, kể cả khi lưới đang lọc.</summary>
        private void Count_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StatusText.Text = $"Tổng số sản phẩm: {_repository.CountProducts()}.";
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex);
                StatusText.Text = "Không đếm được sản phẩm. Hãy kiểm tra kết nối và thử lại.";
            }
        }

        /// <summary>Kiểm tra dữ liệu nhập, thêm sản phẩm và tải lại lưới.</summary>
        private void CreateProduct_Click(object sender, RoutedEventArgs e)
        {
            string name = ProductNameBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                StatusText.Text = "Hãy nhập tên sản phẩm.";
                ProductNameBox.Focus();
                return;
            }

            var priceStyle = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            if (!decimal.TryParse(ProductPriceBox.Text.Trim(), priceStyle,
                    CultureInfo.CurrentCulture, out decimal price)
                || price < 0 || price > 9999999999999999.99m
                || decimal.Round(price, 2) != price)
            {
                StatusText.Text = "Giá phải không âm, tối đa 16 chữ số phần nguyên và 2 chữ số thập phân.";
                ProductPriceBox.Focus();
                return;
            }

            if (!int.TryParse(ProductStockBox.Text, out int stock) || stock < 0)
            {
                StatusText.Text = "Tồn kho phải là số nguyên không âm.";
                ProductStockBox.Focus();
                return;
            }

            try
            {
                int affected = _repository.CreateProduct(new Product
                {
                    Name = name,
                    Price = price,
                    Stock = stock
                });
                if (affected != 1)
                {
                    StatusText.Text = "Chưa xác nhận được kết quả thêm. Hãy bấm Tìm để kiểm tra.";
                    return;
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex);
                StatusText.Text = "Thao tác thêm gặp lỗi. Hãy bấm Tìm để kiểm tra trước khi thử lại.";
                return;
            }

            ProductNameBox.Clear();
            ProductPriceBox.Clear();
            ProductStockBox.Clear();

            try
            {
                StatusText.Text = $"Đã thêm {name}. Lưới hiện {ReloadProducts()} sản phẩm theo bộ lọc.";
            }
            catch (SqlException ex)
            {
                Debug.WriteLine(ex);
                StatusText.Text = "Đã thêm sản phẩm. Hãy bấm Tìm để tải lại lưới.";
            }
        }

        /// <summary>Tải lưới theo từ khóa hiện tại và trả về số dòng hiển thị.</summary>
        private int ReloadProducts()
        {
            var products = _repository.Search(SearchBox.Text.Trim());
            ProductsGrid.ItemsSource = products;
            return products.Count;
        }
    }
}
