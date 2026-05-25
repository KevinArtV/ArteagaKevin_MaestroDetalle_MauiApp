using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;
using Dapper;
using MaestroDetalle_MauiApp.Models;

namespace MaestroDetalle_MauiApp.Services
{
    public class DatabaseService
    {
        private readonly string connectionString;

        // Singleton instance for easy global access
        private static DatabaseService? _instance;
        public static DatabaseService Instance => _instance ??= new DatabaseService();

        public DatabaseService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "cooperativa.db");
            connectionString = $"Data Source={dbPath}";

            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            // Enable foreign keys in SQLite
            connection.Execute("PRAGMA foreign_keys = ON;");

            // Create Autobuses table
            // We use INTEGER PRIMARY KEY AUTOINCREMENT so IDs are generated automatically.
            connection.Execute(@"
                CREATE TABLE IF NOT EXISTS Autobuses (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Conductor TEXT NOT NULL,
                    Ruta TEXT NOT NULL,
                    Capacidad INTEGER NOT NULL,
                    Marca TEXT NOT NULL
                );
            ");

            // Create Viajes table with Foreign Key linking to Autobuses
            connection.Execute(@"
                CREATE TABLE IF NOT EXISTS Viajes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    AutobusId INTEGER NOT NULL,
                    Origen TEXT NOT NULL,
                    Destino TEXT NOT NULL,
                    FechaHora TEXT NOT NULL,
                    Tarifa REAL NOT NULL,
                    FOREIGN KEY(AutobusId) REFERENCES Autobuses(Id) ON DELETE CASCADE
                );
            ");
        }

        private SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(connectionString);
            connection.Open();
            connection.Execute("PRAGMA foreign_keys = ON;");
            return connection;
        }

        // ==========================================
        // CRUD FOR AUTOBUSES (MASTER)
        // ==========================================

        public List<Autobus> GetAutobuses()
        {
            using var connection = GetConnection();
            return connection.Query<Autobus>("SELECT * FROM Autobuses").ToList();
        }

        public Autobus? GetAutobusById(int id)
        {
            using var connection = GetConnection();
            return connection.QueryFirstOrDefault<Autobus>(
                "SELECT * FROM Autobuses WHERE Id = @Id", new { Id = id });
        }

        public void CreateAutobus(Autobus autobus)
        {
            using var connection = GetConnection();
            // If Id is specified and not 0, we can insert it, otherwise we let AUTOINCREMENT handle it
            if (autobus.Id > 0)
            {
                connection.Execute(
                    "INSERT INTO Autobuses (Id, Conductor, Ruta, Capacidad, Marca) " +
                    "VALUES (@Id, @Conductor, @Ruta, @Capacidad, @Marca)", autobus);
            }
            else
            {
                var id = connection.QuerySingle<int>(
                    "INSERT INTO Autobuses (Conductor, Ruta, Capacidad, Marca) " +
                    "VALUES (@Conductor, @Ruta, @Capacidad, @Marca); " +
                    "SELECT last_insert_rowid();", autobus);
                autobus.Id = id;
            }
        }

        public void UpdateAutobus(Autobus autobus)
        {
            using var connection = GetConnection();
            var affected = connection.Execute(
                "UPDATE Autobuses " +
                "SET Conductor = @Conductor, Ruta = @Ruta, Capacidad = @Capacidad, Marca = @Marca " +
                "WHERE Id = @Id", autobus);

            if (affected == 0)
            {
                throw new Exception($"No se pudo actualizar el autobús con ID {autobus.Id}");
            }
        }

        public void DeleteAutobus(int id)
        {
            using var connection = GetConnection();
            var affected = connection.Execute("DELETE FROM Autobuses WHERE Id = @Id", new { Id = id });
            if (affected == 0)
            {
                throw new Exception($"No se encontró el autobús con ID {id} para eliminar");
            }
        }

        // ==========================================
        // CRUD FOR VIAJES (DETAIL)
        // ==========================================

        public List<Viaje> GetViajesByAutobusId(int autobusId)
        {
            using var connection = GetConnection();
            // Retrieve viajes from DB
            // SQLite datetime is stored as string, Dapper converts it to DateTime when queried
            var rawViajes = connection.Query<dynamic>(
                "SELECT * FROM Viajes WHERE AutobusId = @AutobusId ORDER BY FechaHora DESC",
                new { AutobusId = autobusId }).ToList();

            var list = new List<Viaje>();
            foreach (var item in rawViajes)
            {
                list.Add(new Viaje
                {
                    Id = (int)item.Id,
                    AutobusId = (int)item.AutobusId,
                    Origen = (string)item.Origen,
                    Destino = (string)item.Destino,
                    FechaHora = DateTime.Parse((string)item.FechaHora),
                    Tarifa = (double)item.Tarifa
                });
            }
            return list;
        }

        public void CreateViaje(Viaje viaje)
        {
            using var connection = GetConnection();
            // Store FechaHora as ISO 8601 string
            var param = new
            {
                viaje.AutobusId,
                viaje.Origen,
                viaje.Destino,
                FechaHora = viaje.FechaHora.ToString("o"), // ISO 8601 Roundtrip
                viaje.Tarifa
            };

            var id = connection.QuerySingle<int>(
                "INSERT INTO Viajes (AutobusId, Origen, Destino, FechaHora, Tarifa) " +
                "VALUES (@AutobusId, @Origen, @Destino, @FechaHora, @Tarifa); " +
                "SELECT last_insert_rowid();", param);
            viaje.Id = id;
        }

        public void UpdateViaje(Viaje viaje)
        {
            using var connection = GetConnection();
            var param = new
            {
                viaje.Id,
                viaje.AutobusId,
                viaje.Origen,
                viaje.Destino,
                FechaHora = viaje.FechaHora.ToString("o"),
                viaje.Tarifa
            };

            var affected = connection.Execute(
                "UPDATE Viajes " +
                "SET Origen = @Origen, Destino = @Destino, FechaHora = @FechaHora, Tarifa = @Tarifa " +
                "WHERE Id = @Id", param);

            if (affected == 0)
            {
                throw new Exception($"No se pudo actualizar el viaje con ID {viaje.Id}");
            }
        }

        public void DeleteViaje(int id)
        {
            using var connection = GetConnection();
            var affected = connection.Execute("DELETE FROM Viajes WHERE Id = @Id", new { Id = id });
            if (affected == 0)
            {
                throw new Exception($"No se encontró el viaje con ID {id} para eliminar");
            }
        }
    }
}
