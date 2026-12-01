using Microsoft.Data.Sqlite;
using ShopList.Maui.Data.Configuration;
using ShopList.Maui.Models;

namespace ShopList.Maui.Data
{
    public static class AppSQLiteDatabase
    {
        public static async Task InitializeDatabaseAsync()
        {
            // Creamos la base de datos si no existe
            using var connection = 
                new SqliteConnection($"Data Source={Constants.DatabasePath}");
            await connection.OpenAsync();
            // Creamos la tabla
            using var command = connection.CreateCommand();
            command.CommandText = 
                @"CREATE TABLE IF NOT EXISTS ShopListItems(
                    Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    Nombre NVARCHAR(64) NOT NULL,
                    Cantidad INTEGER NOT NULL DEFAULT 1,
                    Comprado INTEGER NOT NULL DEFAULT 0)";
            await command.ExecuteNonQueryAsync();
        }

        public static async Task<IEnumerable<ShopListItem>> GetAllAsync()
        {
            using var connection = 
                new SqliteConnection($"Data Source={Constants.DatabasePath}");
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT * FROM ShopListItems";
            var reader = command.ExecuteReader();

            var items = new List<ShopListItem>();
            while (await reader.ReadAsync())
            {
                var item = new ShopListItem
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Cantidad = reader.GetInt32(2),
                    Comprado = reader.GetInt32(3) == 0 ? false : true,
                };
                items.Add(item);
            }
            return items;
        }

        public static async Task AddAsync(ShopListItem item)
        {
            using var connection =
                new SqliteConnection($"Data Source={Constants.DatabasePath}");
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = 
                @"INSERT INTO ShopListItems
                    (Nombre, Cantidad Comprado)
                    VALUES ($nombre, $cantidad, $comprado)";
            command.Parameters.AddWithValue("$nombre", item.Nombre);
            command.Parameters.AddWithValue("$cantidad", item.Cantidad);
            command.Parameters.AddWithValue("$comprado", item.Comprado);
            await command.ExecuteNonQueryAsync();
        }
    }
}
