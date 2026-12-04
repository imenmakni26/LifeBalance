using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Models.Entities;
using Microsoft.EntityFrameworkCore;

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
        private readonly ILifeBalanceDbContextFactory _dbFactory;

        public CategoryService(ILifeBalanceDbContextFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<CategoryModel>> GetCategoriesAsync(Guid userId, int? typeFilter = null, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            bool hasAny = await db.Categories.AnyAsync(c => c.UtilisateurId == userId, ct);
            if (!hasAny)
            {
                (string Name, int Type)[] defaults =
                {
                    ("Salaire", 0),
                    ("Alimentation", 1),
                    ("Logement", 1),
                    ("Transport", 1),
                    ("Services", 1),
                    ("Travail", 2)
                };

                foreach (var d in defaults)
                {
                    db.Categories.Add(new CategorieEntity
                    {
                        Id = Guid.NewGuid(),
                        UtilisateurId = userId,
                        Nom = d.Name,
                        TypeCategorie = d.Type
                    });
                }
                await db.SaveChangesAsync(ct);
            }

            return await db.Categories.AsNoTracking()
                .Where(c => c.UtilisateurId == userId && (!typeFilter.HasValue || c.TypeCategorie == typeFilter.Value))
                .OrderBy(c => c.TypeCategorie)
                .ThenBy(c => c.Nom)
                .Select(c => new CategoryModel
                {
                    Id = c.Id,
                    UserId = c.UtilisateurId,
                    Name = c.Nom,
                    TypeValue = c.TypeCategorie
                })
                .ToListAsync(ct);
        }

        public async Task<(bool Added, string Message)> AddCategoryAsync(Guid userId, string name, int type, CancellationToken ct = default)
        {
            string trimmed = name?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmed))
                return (false, "Veuillez saisir un nom de catégorie.");

            if (!Enum.IsDefined(typeof(CategoryType), type))
                return (false, "Type de catégorie invalide.");

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            bool exists = await db.Categories.AnyAsync(
                c => c.UtilisateurId == userId && c.Nom == trimmed && c.TypeCategorie == type, ct);

            if (exists)
                return (false, "Cette catégorie existe déjà pour ce type.");

            db.Categories.Add(new CategorieEntity
            {
                Id = Guid.NewGuid(),
                UtilisateurId = userId,
                Nom = trimmed,
                TypeCategorie = type
            });

            try
            {
                await db.SaveChangesAsync(ct);
                return (true, "Catégorie ajoutée.");
            }
            catch (DbUpdateException)
            {
                return (false, "Cette catégorie existe déjà pour ce type.");
            }
        }

        public async Task<(bool Deleted, string Message)> DeleteCategoryAsync(Guid userId, Guid categoryId, CancellationToken ct = default)
        {
            try
            {
                await using var db = await _dbFactory.CreateDbContextAsync(ct);
                var category = await db.Categories
                    .FirstOrDefaultAsync(c => c.Id == categoryId && c.UtilisateurId == userId, ct);
                if (category == null)
                    return (false, "Catégorie introuvable.");

                db.Categories.Remove(category);
                await db.SaveChangesAsync(ct);
                return (true, "Catégorie supprimée.");
            }
            catch (DbUpdateException)
            {
                return (false, "Impossible de supprimer : cette catégorie est utilisée par des transactions, budgets ou paiements.");
            }
        }
    }
}
