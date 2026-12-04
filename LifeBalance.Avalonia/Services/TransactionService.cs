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
    public interface ITransactionService
    {
        Task<List<FinancialTransactionModel>> GetTransactionsAsync(
            Guid userId,
            Guid? accountFilter = null,
            Guid? categoryFilter = null,
            int? typeFilter = null,
            DateTime? monthFilter = null,
            CancellationToken ct = default);

        Task<(bool Success, string Message)> AddTransactionAsync(
            Guid userId,
            Guid accountId,
            Guid categoryId,
            int type,
            decimal amount,
            string description,
            DateTime? transactionDate = null,
            CancellationToken ct = default);

        Task<(bool Success, string Message)> UpdateTransactionAsync(Guid userId, Guid transactionId, decimal amount, string description, CancellationToken ct = default);
        Task<(bool Success, string Message)> ReverseTransactionAsync(Guid userId, Guid transactionId, CancellationToken ct = default);
        Task<(bool Success, string Message)> DeleteTransactionAsync(Guid userId, Guid transactionId, CancellationToken ct = default);
    }

    public sealed class TransactionService : ITransactionService
    {
        private readonly ILifeBalanceDbContextFactory _dbFactory;

        public TransactionService(ILifeBalanceDbContextFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<FinancialTransactionModel>> GetTransactionsAsync(
            Guid userId,
            Guid? accountFilter = null,
            Guid? categoryFilter = null,
            int? typeFilter = null,
            DateTime? monthFilter = null,
            CancellationToken ct = default)
        {
            DateTime? monthStart = monthFilter.HasValue
                ? new DateTime(monthFilter.Value.Year, monthFilter.Value.Month, 1)
                : null;
            DateTime? monthEnd = monthStart?.AddMonths(1).AddDays(-1);

            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            var query = db.TransactionsFinancieres.AsNoTracking()
                .Where(tr => tr.CompteFinancier.UtilisateurId == userId);

            if (accountFilter.HasValue)
                query = query.Where(tr => tr.CompteFinancierId == accountFilter.Value);
            if (categoryFilter.HasValue)
                query = query.Where(tr => tr.CategorieId == categoryFilter.Value);
            if (typeFilter.HasValue)
                query = query.Where(tr => tr.Type == typeFilter.Value);
            if (monthStart.HasValue && monthEnd.HasValue)
                query = query.Where(tr => tr.DateTransaction >= monthStart.Value && tr.DateTransaction <= monthEnd.Value);

            return await query
                .OrderByDescending(tr => tr.DateTransaction)
                .ThenByDescending(tr => tr.DateCreation)
                .Select(tr => new FinancialTransactionModel
                {
                    Id = tr.Id,
                    AccountId = tr.CompteFinancierId,
                    AccountName = tr.CompteFinancier.Nom,
                    CategoryId = tr.CategorieId,
                    CategoryName = tr.Categorie.Nom,
                    TypeValue = tr.Type,
                    Amount = tr.Montant,
                    Description = tr.Description,
                    TransactionDate = tr.DateTransaction,
                    CreatedAt = tr.DateCreation
                })
                .ToListAsync(ct);
        }

        public async Task<(bool Success, string Message)> AddTransactionAsync(
            Guid userId,
            Guid accountId,
            Guid categoryId,
            int type,
            decimal amount,
            string description,
            DateTime? transactionDate = null,
            CancellationToken ct = default)
        {
            if (!Enum.IsDefined(typeof(TransactionType), type))
                return (false, "Type de transaction invalide.");

            if (amount <= 0)
                return (false, "Le montant doit être strictement positif.");

            if (string.IsNullOrWhiteSpace(description))
                return (false, "Veuillez saisir une description.");

            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            bool accountValid = await db.ComptesFinanciers.AnyAsync(
                c => c.Id == accountId && c.UtilisateurId == userId && !c.EstArchive, ct);
            if (!accountValid)
                return (false, "Compte financier invalide ou archivé.");

            var category = await db.Categories.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == categoryId && c.UtilisateurId == userId, ct);
            if (category == null)
                return (false, "Catégorie introuvable.");
            if (category.TypeCategorie != type)
                return (false, "Le type de la transaction ne correspond pas au type de la catégorie.");

            db.TransactionsFinancieres.Add(new TransactionFinanciereEntity
            {
                Id = Guid.NewGuid(),
                CompteFinancierId = accountId,
                CategorieId = categoryId,
                Type = type,
                Montant = amount,
                Description = description.Trim(),
                DateTransaction = (transactionDate ?? DateTime.Today).Date,
                DateCreation = DateTimeOffset.Now
            });
            await db.SaveChangesAsync(ct);

            return (true, "Transaction enregistrée.");
        }

        public async Task<(bool Success, string Message)> UpdateTransactionAsync(Guid userId, Guid transactionId, decimal amount, string description, CancellationToken ct = default)
        {
            if (amount <= 0)
                return (false, "Le montant doit être strictement positif.");

            if (string.IsNullOrWhiteSpace(description))
                return (false, "Veuillez saisir une description.");

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var tx = await db.TransactionsFinancieres
                .FirstOrDefaultAsync(t => t.Id == transactionId && t.CompteFinancier.UtilisateurId == userId, ct);
            if (tx == null)
                return (false, "Transaction introuvable.");

            bool isReferenced = await db.PaiementsPlanifies.AnyAsync(p => p.TransactionId == transactionId, ct)
                             || await db.ContributionsEpargne.AnyAsync(c => c.TransactionId == transactionId, ct);
            if (isReferenced)
                return (false, "Cette transaction est liée à un paiement planifié ou une contribution d'épargne et ne peut pas être modifiée.");

            tx.Montant = amount;
            tx.Description = description.Trim();
            await db.SaveChangesAsync(ct);
            return (true, "Transaction mise à jour.");
        }

        public async Task<(bool Success, string Message)> ReverseTransactionAsync(Guid userId, Guid transactionId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var tx = await db.TransactionsFinancieres
                .FirstOrDefaultAsync(t => t.Id == transactionId && t.CompteFinancier.UtilisateurId == userId, ct);
            if (tx == null)
                return (false, "Transaction introuvable.");

            bool isReferenced = await db.PaiementsPlanifies.AnyAsync(p => p.TransactionId == transactionId, ct)
                             || await db.ContributionsEpargne.AnyAsync(c => c.TransactionId == transactionId, ct);
            if (isReferenced)
                return (false, "Cette transaction est liée à un paiement planifié ou une contribution d'épargne et ne peut pas être annulée ici.");

            int reverseType = tx.Type == (int)TransactionType.Income
                ? (int)TransactionType.Expense
                : (int)TransactionType.Income;

            db.TransactionsFinancieres.Add(new TransactionFinanciereEntity
            {
                Id = Guid.NewGuid(),
                CompteFinancierId = tx.CompteFinancierId,
                CategorieId = tx.CategorieId,
                Type = reverseType,
                Montant = tx.Montant,
                Description = $"[Annulation] {tx.Description}",
                DateTransaction = DateTime.Today,
                DateCreation = DateTimeOffset.Now
            });

            await db.SaveChangesAsync(ct);
            return (true, "Transaction annulée par écriture compensatoire.");
        }

        public Task<(bool Success, string Message)> DeleteTransactionAsync(Guid userId, Guid transactionId, CancellationToken ct = default)
        {
            return ReverseTransactionAsync(userId, transactionId, ct);
        }
    }
}
