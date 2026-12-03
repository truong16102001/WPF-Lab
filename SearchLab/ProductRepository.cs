using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace SearchLab
{
    public sealed class ProductRepository
    {
        private readonly string _connectionString;

        /// <summary>Lưu chuỗi kết nối để dùng khi có thao tác DB.</summary>
        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>Dùng ExecuteReader để đọc các sản phẩm khớp từ khóa.</summary>
        public List<Product> Search(string keyword)
        {
            var products = new List<Product>();

            using var connection = new SqlConnection(_connectionString);
            using var command = connection.CreateCommand();

            command.CommandText = """
            SELECT Id, Name, Price, Stock
            FROM dbo.Product WITH (READCOMMITTEDLOCK)
            WHERE @keyword = N''
            OR CHARINDEX(@keyword, Name COLLATE Latin1_General_100_CI_AI) > 0
            ORDER BY Id;
            """;

            command.Parameters.Add("@keyword", SqlDbType.NVarChar, 100).Value = keyword;

            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2),
                    Stock = reader.GetInt32(3)
                });
            }

            return products;
        }

        public async Task<List<Product>> SearchAsync(string keyword)
        {
            var products = new List<Product>();

            using var connection = new SqlConnection(_connectionString);
            using var command = connection.CreateCommand();

            command.CommandText = """
            SELECT Id, Name, Price, Stock
            FROM dbo.Product WITH (READCOMMITTEDLOCK)
            WHERE @keyword = N''
            OR CHARINDEX(@keyword, Name COLLATE Latin1_General_100_CI_AI) > 0
            ORDER BY Id;
            """;

            command.Parameters.Add("@keyword", SqlDbType.NVarChar, 100).Value = keyword;

            await connection.OpenAsync();

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2),
                    Stock = reader.GetInt32(3)
                });
            }

            return products;
        }

        /// <summary>Dùng ExecuteScalar để lấy tổng số sản phẩm trong bảng.</summary>
        public int CountProducts()
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = connection.CreateCommand();

            command.CommandText = "SELECT COUNT(*) FROM dbo.Product;";
            connection.Open();

            return (int)command.ExecuteScalar()!;
        }

        /// <summary>Thêm sản phẩm và trả về số dòng đã ghi. SQL Server tự cấp Id.</summary>
        public int CreateProduct(Product product)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = connection.CreateCommand();

            command.CommandText = """
                INSERT INTO dbo.Product (Name, Price, Stock)
                VALUES (@name, @price, @stock);
                """;

            command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = product.Name;

            var price = command.Parameters.Add("@price", SqlDbType.Decimal);
            price.Precision = 18;
            price.Scale = 2;
            price.Value = product.Price;

            command.Parameters.Add("@stock", SqlDbType.Int).Value = product.Stock;

            connection.Open();
            return command.ExecuteNonQuery();
        }

    }
}
