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
        Task AddAccountAsync(Guid userId, string name, int type, decimal initialBalance, string currency = "TND", CancellationToken ct = default);
        Task ToggleArchiveAsync(Guid userId, Guid accountId, CancellationToken ct = default);
        Task DeleteAccountAsync(Guid userId, Guid accountId, CancellationToken ct = default);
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

        public async Task AddAccountAsync(Guid userId, string name, int type, decimal initialBalance, string currency = "TND", CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return;

            string normCurrency = string.IsNullOrWhiteSpace(currency) ? "TND" : currency.Trim().ToUpperInvariant();
            if (normCurrency.Length > 3)
                normCurrency = normCurrency.Substring(0, 3);

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            db.ComptesFinanciers.Add(new CompteFinancierEntity
            {
                Id = Guid.NewGuid(),
                UtilisateurId = userId,
                Nom = name.Trim(),
                TypeCompte = type,
                SoldeInitial = initialBalance,
                Devise = normCurrency,
                EstArchive = false
            });
            await db.SaveChangesAsync(ct);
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

        public async Task DeleteAccountAsync(Guid userId, Guid accountId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var account = await db.ComptesFinanciers
                .FirstOrDefaultAsync(c => c.Id == accountId && c.UtilisateurId == userId, ct);
            if (account == null)
                return;

            db.ComptesFinanciers.Remove(account);
            await db.SaveChangesAsync(ct);
        }
    }
}
