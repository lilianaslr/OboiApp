using System;
using System.Collections.Generic;
using MySqlConnector;

namespace OboiApp.Models
{
    public class ProductItem
    {
        public int Id { get; set; }
        public string Article { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal MinPrice { get; set; }
        public decimal RollWidth { get; set; }
        public string TypeName { get; set; } = string.Empty;
    }

    public class MaterialItem
    {
        public string Name { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
    }

    public class DatabaseService
    {
        private readonly string _connectionString = "Server=localhost;User ID=root;Password=12345;Database=sletsova2;";

        public List<ProductItem> GetProducts()
        {
            var products = new List<ProductItem>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string sql = @"SELECT p.id, p.article, p.name, p.min_price, p.roll_width, t.name AS type_name 
                               FROM products p 
                               JOIN product_types t ON p.product_type_id = t.id";
                using (var command = new MySqlCommand(sql, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new ProductItem
                            {
                                Id = reader.GetInt32("id"),
                                Article = reader.GetString("article"),
                                Name = reader.GetString("name"),
                                MinPrice = reader.GetDecimal("min_price"),
                                RollWidth = reader.GetDecimal("roll_width"),
                                TypeName = reader.GetString("type_name")
                            });
                        }
                    }
                }
            }
            return products;
        }

        public decimal CalculateProductCost(int productId)
        {
            decimal totalCost = 0;
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string sql = @"SELECT m.price, pm.quantity 
                               FROM product_materials pm 
                               JOIN materials m ON pm.material_id = m.id 
                               WHERE pm.product_id = @productId";
                using (var command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@productId", productId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            decimal price = reader.IsDBNull(0) ? 0 : reader.GetDecimal(0);
                            decimal quantity = reader.IsDBNull(1) ? 0 : reader.GetDecimal(1);
                            totalCost += price * quantity;
                        }
                    }
                }
            }
            return Math.Round(totalCost, 2);
        }

        public List<MaterialItem> GetMaterialsForProduct(int productId)
        {
            var materials = new List<MaterialItem>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string sql = @"SELECT m.name, pm.quantity, m.unit 
                               FROM product_materials pm 
                               JOIN materials m ON pm.material_id = m.id 
                               WHERE pm.product_id = @productId";
                using (var command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@productId", productId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            materials.Add(new MaterialItem
                            {
                                Name = reader.GetString("name"),
                                Quantity = reader.GetDecimal("quantity"),
                                Unit = reader.GetString("unit")
                            });
                        }
                    }
                }
            }
            return materials;
        }

        public void AddProduct(string article, string name, int typeId, decimal minPrice, decimal rollWidth)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string sql = @"INSERT INTO products (article, name, product_type_id, min_price, roll_width) 
                               VALUES (@article, @name, @typeId, @minPrice, @rollWidth)";
                using (var command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@article", article);
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@typeId", typeId);
                    command.Parameters.AddWithValue("@minPrice", minPrice);
                    command.Parameters.AddWithValue("@rollWidth", rollWidth);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProduct(int id, string article, string name, int typeId, decimal minPrice, decimal rollWidth)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string sql = @"UPDATE products 
                               SET article = @article, 
                                   name = @name, 
                                   product_type_id = @typeId, 
                                   min_price = @minPrice, 
                                   roll_width = @rollWidth 
                               WHERE id = @id";
                using (var command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@article", article);
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@typeId", typeId);
                    command.Parameters.AddWithValue("@minPrice", minPrice);
                    command.Parameters.AddWithValue("@rollWidth", rollWidth);
                    command.ExecuteNonQuery();
                }
            }
        }

        public bool Login(string login, string password)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                string sql = "SELECT COUNT(*) FROM users WHERE login = @login AND password = @password";
                using (var command = new MySqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@password", password);
                    
                    long count = (long)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        // МЕТОД ДЛЯ РАСЧЕТА (МОДУЛЬ 4) - ИСПОЛЬЗУЕТ КОЛОНКУ defect_percent
        public int CalculateMaterialPurchase(int productTypeId, int materialTypeId, int productQuantity, double param1, double param2, double stockQuantity, out string errorMessage)
        {
            errorMessage = "";
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                
                // 1. Получаем коэффициент продукции
                decimal coeff = 1;
                try
                {
                    string sqlType = "SELECT coefficient FROM product_types WHERE id = @typeId";
                    using var cmdType = new MySqlCommand(sqlType, connection);
                    cmdType.Parameters.AddWithValue("@typeId", productTypeId);
                    var coeffObj = cmdType.ExecuteScalar();
                    if (coeffObj == null) { errorMessage = "Тип продукции с таким ID не найден."; return -1; }
                    coeff = Convert.ToDecimal(coeffObj);
                }
                catch { errorMessage = "В таблице product_types нет колонки 'coefficient'."; return -1; }

                // 2. Получаем процент брака (КОЛОНКА defect_percent)
                decimal wastePercent = 0;
                try
                {
                    string sqlWaste = "SELECT defect_percent FROM material_types WHERE id = @matTypeId";
                    using var cmdWaste = new MySqlCommand(sqlWaste, connection);
                    cmdWaste.Parameters.AddWithValue("@matTypeId", materialTypeId);
                    var wasteObj = cmdWaste.ExecuteScalar();
                    if (wasteObj != null) wastePercent = Convert.ToDecimal(wasteObj);
                }
                catch 
                {
                    errorMessage = "Не удалось найти колонку defect_percent в таблице material_types.";
                    return -1;
                }

                // Проверка на отрицательные значения
                if (productQuantity <= 0 || param1 <= 0 || param2 <= 0 || stockQuantity < 0) 
                { 
                    errorMessage = "Параметры не могут быть отрицательными или нулевыми."; 
                    return -1; 
                }

                // Расчет
                decimal needPerOne = (decimal)param1 * (decimal)param2 * coeff;
                needPerOne = needPerOne * (1 + wastePercent);
                decimal totalNeed = needPerOne * productQuantity;
                decimal finalNeed = totalNeed - (decimal)stockQuantity;

                if (finalNeed <= 0) return 0;

                return (int)Math.Ceiling(finalNeed);
            }
        }
    }
}