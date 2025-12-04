using System;
using System.IO;
using Microsoft.Data.Sqlite;
using AutoWorkshopPro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AutoWorkshopPro.Infrastructure.Services
{
    public class BackupService
    {
        private readonly AppDbContext _context;

        public BackupService(AppDbContext context)
        {
            _context = context;
        }

        public void CreateBackup(string destinationPath)
        {
            // Pega a conexão atual
            var connection = _context.Database.GetDbConnection() as SqliteConnection;

            if (connection == null)
                throw new InvalidOperationException("A conexão não é SQLite.");

            string dbPath = connection.DataSource;

            if (!File.Exists(dbPath))
                throw new FileNotFoundException("Banco de dados não encontrado.");

            string fileName = $"backup_{DateTime.Now:yyyy-MM-dd_HH-mm}.db";
            string fullDestPath = Path.Combine(destinationPath, fileName);

            // Garante que a conexão está aberta
            if (connection.State != System.Data.ConnectionState.Open)
                connection.Open();

            // Usa a versão simplificada do Backup
            using (var destination = new SqliteConnection($"Data Source={fullDestPath}"))
            {
                destination.Open();
                // CORREÇÃO: Usando apenas o destino, sem os argumentos extras
                connection.BackupDatabase(destination);
            }
        }

        public void RestoreBackup(string backupFilePath)
        {
            var connection = _context.Database.GetDbConnection();
            string currentDbPath = connection.DataSource;

            SqliteConnection.ClearAllPools();

            // O File.Copy com overwrite (true) funciona bem para restore local simples
            File.Copy(backupFilePath, currentDbPath, true);
        }
    }
}