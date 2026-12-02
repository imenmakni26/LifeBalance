using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using System.Data.SqlClient;

namespace LifeBalance.Avalonia.Services
{
    public interface ICategoryService
    {
        Task<List<CategoryModel>> GetCategoriesAsync(Guid userId, int? typeFilter = null, CancellationToken ct = default);
        Task<(bool Added, string Message)> AddCategoryAsync(Guid userId, string name, int type, CancellationToken ct = default);
        Task<(bool Deleted, string Message)> DeleteCategoryAsync(Guid userId, Guid categoryId, CancellationToken ct = default);
    }

    public sealed class CategoryService : ICategoryService
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public CategoryService(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<CategoryModel>> GetCategoriesAsync(Guid userId, int? typeFilter = null, CancellationToken ct = default)
        {
            var list = new List<CategoryModel>();
            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using var cmd = new SqlCommand(@"
                SELECT Id, UtilisateurId, Nom, TypeCategorie
                FROM dbo.Categories
                WHERE UtilisateurId = @uid AND (@type IS NULL OR TypeCategorie = @type)
                ORDER BY TypeCategorie, Nom;", conn);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@type", (object)typeFilter ?? DBNull.Value);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                list.Add(new CategoryModel
                {
                    Id = reader.GetGuid(0),
                    UserId = reader.GetGuid(1),
                    Name = reader.GetString(2),
                    TypeValue = reader.GetInt32(3)
                });
            }

            return list;
        }

        public async Task<(bool Added, string Message)> AddCategoryAsync(Guid userId, string name, int type, CancellationToken ct = default)
        {
            string trimmed = name?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmed))
                return (false, "Veuillez saisir un nom de catégorie.");

            await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
            await using (var checkCmd = new SqlCommand(@"
                SELECT COUNT(1)
                FROM dbo.Categories
                WHERE UtilisateurId = @uid AND Nom = @nom AND TypeCategorie = @type;", conn))
            {
                checkCmd.Parameters.AddWithValue("@uid", userId);
                checkCmd.Parameters.AddWithValue("@nom", trimmed);
                checkCmd.Parameters.AddWithValue("@type", type);
                if (Convert.ToInt32(await checkCmd.ExecuteScalarAsync(ct)) > 0)
                    return (false, "Cette catégorie existe déjà pour ce type.");
            }

            await using (var insertCmd = new SqlCommand(@"
                INSERT INTO dbo.Categories (Id, UtilisateurId, Nom, TypeCategorie)
                VALUES (@id, @uid, @nom, @type);", conn))
            {
                insertCmd.Parameters.AddWithValue("@id", Guid.NewGuid());
                insertCmd.Parameters.AddWithValue("@uid", userId);
                insertCmd.Parameters.AddWithValue("@nom", trimmed);
                insertCmd.Parameters.AddWithValue("@type", type);
                await insertCmd.ExecuteNonQueryAsync(ct);
            }

            return (true, "Catégorie ajoutée.");
        }

        public async Task<(bool Deleted, string Message)> DeleteCategoryAsync(Guid userId, Guid categoryId, CancellationToken ct = default)
        {
            try
            {
                await using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
                await using var cmd = new SqlCommand(@"
                    DELETE FROM dbo.Categories
                    WHERE Id = @id AND UtilisateurId = @uid;", conn);
                cmd.Parameters.AddWithValue("@id", categoryId);
                cmd.Parameters.AddWithValue("@uid", userId);
                await cmd.ExecuteNonQueryAsync(ct);
                return (true, "Catégorie supprimée.");
            }
            catch (SqlException)
            {
                return (false, "Impossible de supprimer : cette catégorie est utilisée par des transactions, budgets ou paiements.");
            }
        }
    }
}
