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
    public interface IFinanceAccountService
    {
        Task<List<FinancialAccountModel>> GetAccountsAsync(Guid userId, bool activeOnly = false, CancellationToken ct = default);
        Task<OperationResult> AddAccountAsync(Guid userId, string name, int type, decimal initialBalance, string currency = "TND", CancellationToken ct = default);
        Task ToggleArchiveAsync(Guid userId, Guid accountId, CancellationToken ct = default);
        Task<OperationResult> DeleteAccountAsync(Guid userId, Guid accountId, CancellationToken ct = default);
    }

    public sealed class FinanceAccountService : IFinanceAccountService
    {
        private readonly ILifeBalanceDbContextFactory _dbFactory;

        public FinanceAccountService(ILifeBalanceDbContextFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<FinancialAccountModel>> GetAccountsAsync(Guid userId, bool activeOnly = false, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            return await db.ComptesFinanciers.AsNoTracking()
                .Where(c => c.UtilisateurId == userId && (!activeOnly || !c.EstArchive))
                .OrderBy(c => c.EstArchive)
                .ThenBy(c => c.Nom)
                .Select(c => new FinancialAccountModel
                {
                    Id = c.Id,
                    UserId = c.UtilisateurId,
                    Name = c.Nom,
                    TypeValue = c.TypeCompte,
                    InitialBalance = c.SoldeInitial,
                    Currency = c.Devise,
                    IsArchived = c.EstArchive,
                    CurrentBalance = c.SoldeInitial + (c.TransactionsFinancieres
                        .Select(tr => (decimal?)(tr.Type == 0 ? tr.Montant : -tr.Montant))
                        .Sum() ?? 0m)
                })
                .ToListAsync(ct);
        }

        public async Task<OperationResult> AddAccountAsync(Guid userId, string name, int type, decimal initialBalance, string currency = "TND", CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return OperationResult.Fail("Le nom du compte est requis.");

            if (!Enum.IsDefined(typeof(AccountType), type))
                return OperationResult.Fail("Type de compte invalide.");

            string normCurrency = string.IsNullOrWhiteSpace(currency) ? "TND" : currency.Trim().ToUpperInvariant();
            if (!string.Equals(normCurrency, "TND", StringComparison.OrdinalIgnoreCase))
                return OperationResult.Fail("Seule la devise TND est supportée dans la version actuelle.");

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            db.ComptesFinanciers.Add(new CompteFinancierEntity
            {
                Id = Guid.NewGuid(),
                UtilisateurId = userId,
                Nom = name.Trim(),
                TypeCompte = type,
                SoldeInitial = initialBalance,
                Devise = "TND",
                EstArchive = false
            });
            await db.SaveChangesAsync(ct);
            return OperationResult.Ok("Compte créé.");
        }

        public async Task ToggleArchiveAsync(Guid userId, Guid accountId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var account = await db.ComptesFinanciers
                .FirstOrDefaultAsync(c => c.Id == accountId && c.UtilisateurId == userId, ct);
            if (account == null)
                return;

            account.EstArchive = !account.EstArchive;
            await db.SaveChangesAsync(ct);
        }

        public async Task<OperationResult> DeleteAccountAsync(Guid userId, Guid accountId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var account = await db.ComptesFinanciers
                .FirstOrDefaultAsync(c => c.Id == accountId && c.UtilisateurId == userId, ct);
            if (account == null)
                return OperationResult.Fail("Compte introuvable.");

            bool hasTransactions = await db.TransactionsFinancieres
                .AnyAsync(t => t.CompteFinancierId == accountId, ct);
            if (hasTransactions)
            {
                account.EstArchive = true;
                await db.SaveChangesAsync(ct);
                return OperationResult.Fail("Ce compte possède un historique financier et ne peut pas être supprimé définitivement. Il a été archivé.");
            }

            db.ComptesFinanciers.Remove(account);
            await db.SaveChangesAsync(ct);
            return OperationResult.Ok("Compte supprimé.");
        }
    }
}
