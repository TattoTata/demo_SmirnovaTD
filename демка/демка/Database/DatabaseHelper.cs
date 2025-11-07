using System;
using System.Collections.Generic;
using System.Configuration;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using OOO_Obuv.Models;

namespace OOO_Obuv.Database
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString = "Data Source=adclg1;Initial Catalog=OOO_Obuv;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // Улучшенная проверка подключения с детальной диагностикой
        public static bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    // Убрал сообщение об успехе, чтобы не мешало
                    return true;
                }
            }
            catch (SqlException sqlEx)
            {
                string errorMessage = GetSqlErrorMessage(sqlEx);
                MessageBox.Show(errorMessage, "Ошибка подключения к SQL Server",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Общая ошибка подключения: {ex.Message}", "Ошибка подключения",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Детальная диагностика ошибок SQL Server
        private static string GetSqlErrorMessage(SqlException ex)
        {
            switch (ex.Number)
            {
                case 18456: // Ошибка аутентификации
                    return $"Ошибка аутентификации (18456):\nНеверный логин или пароль.\n\nПроверьте:\n- Логин и пароль в строке подключения\n- Разрешена ли SQL Server Authentication на сервере";

                case 4060: // Ошибка базы данных
                    return $"Ошибка базы данных (4060):\nБаза данных 'OOO_Obuv' не найдена.\n\nПроверьте:\n- Существует ли база данных OOO_Obuv на сервере";

                case 53: // Сетевая ошибка
                    return $"Сетевая ошибка (53):\nСервер adclg1 не найден.\n\nПроверьте:\n- Доступен ли сервер adclg1 в сети";

                case -1: // Ошибка подключения
                    return $"Ошибка подключения (-1):\nНе удалось установить соединение с сервером.";

                case 229: // Ошибка прав доступа
                    return $"Ошибка прав доступа (229):\nНедостаточно прав для выполнения операции.\n\nПроверьте:\n- Права пользователя на чтение/запись в базе данных";

                default:
                    return $"Ошибка SQL Server ({ex.Number}): {ex.Message}";
            }
        }

        public static User AuthenticateUser(string login, string password)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT u.UserID, u.FullName, u.Login, u.Password, u.RoleID, r.RoleName 
                        FROM Users u 
                        INNER JOIN Roles r ON u.RoleID = r.RoleID 
                        WHERE u.Login = @Login AND u.Password = @Password";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Login", login);
                        command.Parameters.AddWithValue("@Password", password);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    UserID = reader.GetInt32(0),
                                    FullName = reader.GetString(1),
                                    Login = reader.GetString(2),
                                    Password = reader.GetString(3),
                                    RoleID = reader.GetInt32(4),
                                    RoleName = reader.GetString(5)
                                };
                            }
                            else
                            {
                                MessageBox.Show("Пользователь с такими логином и паролем не найден.", "Ошибка входа",
                                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return null;
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                string errorMessage = GetSqlErrorMessage(sqlEx);
                MessageBox.Show($"Ошибка при аутентификации:\n{errorMessage}", "Ошибка SQL Server",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при аутентификации: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static List<Product> GetProducts(string searchTerm = "", string supplierFilter = "", string sortBy = "")
        {
            var products = new List<Product>();

            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT p.ProductID, p.Article, p.ProductName, p.Unit, p.Price, 
                               p.SupplierID, s.SupplierName, p.ManufacturerID, m.ManufacturerName,
                               p.CategoryID, c.CategoryName, p.Discount, p.StockQuantity, 
                               p.Description, p.PhotoPath
                        FROM Products p
                        INNER JOIN Suppliers s ON p.SupplierID = s.SupplierID
                        INNER JOIN Manufacturers m ON p.ManufacturerID = m.ManufacturerID
                        INNER JOIN Categories c ON p.CategoryID = c.CategoryID
                        WHERE 1=1";

                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        query += " AND (p.ProductName LIKE @SearchTerm OR p.Description LIKE @SearchTerm OR m.ManufacturerName LIKE @SearchTerm OR p.Article LIKE @SearchTerm)";
                    }

                    if (!string.IsNullOrEmpty(supplierFilter) && supplierFilter != "Все поставщики")
                    {
                        query += " AND s.SupplierName = @SupplierFilter";
                    }

                    if (sortBy == "QuantityAsc")
                    {
                        query += " ORDER BY p.StockQuantity ASC";
                    }
                    else if (sortBy == "QuantityDesc")
                    {
                        query += " ORDER BY p.StockQuantity DESC";
                    }
                    else
                    {
                        query += " ORDER BY p.ProductName";
                    }

                    using (var command = new SqlCommand(query, connection))
                    {
                        if (!string.IsNullOrEmpty(searchTerm))
                        {
                            command.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");
                        }

                        if (!string.IsNullOrEmpty(supplierFilter) && supplierFilter != "Все поставщики")
                        {
                            command.Parameters.AddWithValue("@SupplierFilter", supplierFilter);
                        }

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                products.Add(new Product
                                {
                                    ProductID = reader.GetInt32(0),
                                    Article = reader.GetString(1),
                                    ProductName = reader.GetString(2),
                                    Unit = reader.GetString(3),
                                    Price = reader.GetDecimal(4),
                                    SupplierID = reader.GetInt32(5),
                                    SupplierName = reader.GetString(6),
                                    ManufacturerID = reader.GetInt32(7),
                                    ManufacturerName = reader.GetString(8),
                                    CategoryID = reader.GetInt32(9),
                                    CategoryName = reader.GetString(10),
                                    Discount = reader.GetInt32(11),
                                    StockQuantity = reader.GetInt32(12),
                                    Description = reader.IsDBNull(13) ? "" : reader.GetString(13),
                                    PhotoPath = reader.IsDBNull(14) ? "" : reader.GetString(14)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return products;
        }

        public static bool AddProduct(Product product)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO Products (Article, ProductName, Unit, Price, SupplierID, ManufacturerID, 
                                            CategoryID, Discount, StockQuantity, Description, PhotoPath)
                        VALUES (@Article, @ProductName, @Unit, @Price, @SupplierID, @ManufacturerID, 
                               @CategoryID, @Discount, @StockQuantity, @Description, @PhotoPath)";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Article", product.Article);
                        command.Parameters.AddWithValue("@ProductName", product.ProductName);
                        command.Parameters.AddWithValue("@Unit", product.Unit);
                        command.Parameters.AddWithValue("@Price", product.Price);
                        command.Parameters.AddWithValue("@SupplierID", product.SupplierID);
                        command.Parameters.AddWithValue("@ManufacturerID", product.ManufacturerID);
                        command.Parameters.AddWithValue("@CategoryID", product.CategoryID);
                        command.Parameters.AddWithValue("@Discount", product.Discount);
                        command.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);
                        command.Parameters.AddWithValue("@Description", product.Description ?? "");
                        command.Parameters.AddWithValue("@PhotoPath", product.PhotoPath ?? "");

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении товара: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        public static bool UpdateProduct(Product product)
        {
            //if (!TestConnection()) return false;

            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = @"
                        UPDATE Products 
                        SET Article = @Article, ProductName = @ProductName, Unit = @Unit, 
                            Price = @Price, SupplierID = @SupplierID, ManufacturerID = @ManufacturerID,
                            CategoryID = @CategoryID, Discount = @Discount, StockQuantity = @StockQuantity,
                            Description = @Description, PhotoPath = @PhotoPath
                        WHERE ProductID = @ProductID";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ProductID", product.ProductID);
                        command.Parameters.AddWithValue("@Article", product.Article);
                        command.Parameters.AddWithValue("@ProductName", product.ProductName);
                        command.Parameters.AddWithValue("@Unit", product.Unit);
                        command.Parameters.AddWithValue("@Price", product.Price);
                        command.Parameters.AddWithValue("@SupplierID", product.SupplierID);
                        command.Parameters.AddWithValue("@ManufacturerID", product.ManufacturerID);
                        command.Parameters.AddWithValue("@CategoryID", product.CategoryID);
                        command.Parameters.AddWithValue("@Discount", product.Discount);
                        command.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);
                        command.Parameters.AddWithValue("@Description", product.Description ?? "");
                        command.Parameters.AddWithValue("@PhotoPath", product.PhotoPath ?? "");

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении товара: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool DeleteProduct(int productId)
        {
            //if (!TestConnection()) return false;

            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();

                    // Проверяем, есть ли товар в заказах
                    string checkQuery = "SELECT COUNT(*) FROM OrderItems WHERE ProductID = @ProductID";
                    using (var checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@ProductID", productId);
                        int orderCount = (int)checkCommand.ExecuteScalar();

                        if (orderCount > 0)
                        {
                            MessageBox.Show("Невозможно удалить товар, который присутствует в заказах.", "Ошибка",
                                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return false;
                        }
                    }

                    string deleteQuery = "DELETE FROM Products WHERE ProductID = @ProductID";
                    using (var command = new SqlCommand(deleteQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ProductID", productId);
                        bool result = command.ExecuteNonQuery() > 0;

                        if (result)
                            MessageBox.Show("Товар успешно удален.", "Успех",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении товара: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static List<KeyValuePair<int, string>> GetCategories()
        {
            var categories = new List<KeyValuePair<int, string>>();

            //if (!TestConnection()) return categories;

            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();

                    string query = "SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName";
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(new KeyValuePair<int, string>(
                                reader.GetInt32(0),
                                reader.GetString(1)
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return categories;
        }

        public static List<KeyValuePair<int, string>> GetManufacturers()
        {
            var manufacturers = new List<KeyValuePair<int, string>>();

            //if (!TestConnection()) return manufacturers;

            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();

                    string query = "SELECT ManufacturerID, ManufacturerName FROM Manufacturers ORDER BY ManufacturerName";
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            manufacturers.Add(new KeyValuePair<int, string>(
                                reader.GetInt32(0),
                                reader.GetString(1)
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки производителей: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return manufacturers;
        }

        public static List<string> GetSuppliers()
        {
            var suppliers = new List<string> { "Все поставщики" };

            //if (!TestConnection()) return suppliers;

            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();

                    string query = "SELECT SupplierName FROM Suppliers ORDER BY SupplierName";
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            suppliers.Add(reader.GetString(0));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return suppliers;
        }

        public static List<Order> GetOrders()
        {
            var orders = new List<Order>();

            //if (!TestConnection()) return orders;

            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string query = @"
                        SELECT o.OrderID, o.OrderNumber, o.OrderDate, o.DeliveryDate, 
                               o.PickupPointID, pp.Address, o.ClientName, o.ReceiptCode, 
                               o.StatusID, os.StatusName
                        FROM Orders o
                        INNER JOIN PickupPoints pp ON o.PickupPointID = pp.PointID
                        INNER JOIN OrderStatuses os ON o.StatusID = os.StatusID
                        ORDER BY o.OrderDate DESC";

                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new Order
                            {
                                OrderID = reader.GetInt32(0),
                                OrderNumber = reader.GetString(1),
                                OrderDate = reader.GetDateTime(2),
                                DeliveryDate = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3),
                                PickupPointID = reader.GetInt32(4),
                                PickupAddress = reader.GetString(5),
                                ClientName = reader.GetString(6),
                                ReceiptCode = reader.GetString(7),
                                StatusID = reader.GetInt32(8),
                                StatusName = reader.GetString(9)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return orders;
        }
    }
}