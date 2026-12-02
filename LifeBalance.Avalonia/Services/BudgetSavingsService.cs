using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Data;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LifeBalance.Avalonia.Services
{
    public interface IBudgetSavingsService
    {
        Task<List<BudgetModel>> GetBudgetsAsync(Guid userId, CancellationToken ct = default);
        Task AddBudgetAsync(Guid userId, Guid? categoryId, decimal amountLimit, DateTime startDate, DateTime endDate, CancellationToken ct = default);
        Task DeleteBudgetAsync(Guid userId, Guid budgetId, CancellationToken ct = default);

        Task<List<SavingsGoalModel>> GetSavingsGoalsAsync(Guid userId, CancellationToken ct = default);
        Task AddSavingsGoalAsync(Guid userId, string name, decimal targetAmount, DateTime? deadline = null, CancellationToken ct = default);
        Task AddContributionAsync(Guid userId, Guid goalId, decimal amount, string note = null, CancellationToken ct = default);
        Task DeleteSavingsGoalAsync(Guid userId, Guid goalId, CancellationToken ct = default);

        Task<List<PlannedPaymentModel>> GetPlannedPaymentsAsync(Guid userId, CancellationToken ct = default);
        Task AddPlannedPaymentAsync(Guid userId, Guid categoryId, string name, decimal amount, DateTime dueDate, CancellationToken ct = default);
        Task<(bool Success, string Message)> ConfirmPlannedPaymentAsync(Guid userId, Guid paymentId, Guid accountId, string idempotencyKey, CancellationToken ct = default);
        Task CancelPlannedPaymentAsync(Guid userId, Guid paymentId, CancellationToken ct = default);
    }

    public sealed class BudgetSavingsService : IBudgetSavingsService
    {
        private readonly ILifeBalanceDbContextFactory _dbFactory;

        public BudgetSavingsService(ILifeBalanceDbContextFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<BudgetModel>> GetBudgetsAsync(Guid userId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            var budgets = await db.Budgets.AsNoTracking()
                .Where(b => b.UtilisateurId == userId)
                .OrderByDescending(b => b.DateDebut)
                .Select(b => new
                {
                    b.Id,
                    b.CategorieId,
                    CategoryName = b.Categorie != null ? b.Categorie.Nom : "Global",
                    b.MontantLimite,
                    b.DateDebut,
                    b.DateFin
                })
                .ToListAsync(ct);

            var result = new List<BudgetModel>(budgets.Count);
            foreach (var b in budgets)
            {
                decimal consumed = await db.TransactionsFinancieres.AsNoTracking()
                    .Where(tr => tr.CompteFinancier.UtilisateurId == userId &&
                                 tr.Type == 1 &&
                                 tr.DateTransaction >= b.DateDebut &&
                                 tr.DateTransaction <= b.DateFin &&
                                 (!b.CategorieId.HasValue || tr.CategorieId == b.CategorieId.Value))
                    .Select(tr => (decimal?)tr.Montant)
                    .SumAsync(ct) ?? 0m;

                result.Add(new BudgetModel
                {
                    Id = b.Id,
                    CategoryId = b.CategorieId,
                    CategoryName = b.CategoryName,
                    AmountLimit = b.MontantLimite,
                    StartDate = b.DateDebut,
                    EndDate = b.DateFin,
                    Consumed = consumed
                });
            }

            return result;
        }

        public async Task AddBudgetAsync(Guid userId, Guid? categoryId, decimal amountLimit, DateTime startDate, DateTime endDate, CancellationToken ct = default)
        {
            if (amountLimit <= 0)
                return;

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            db.Budgets.Add(new BudgetEntity
            {
                Id = Guid.NewGuid(),
                UtilisateurId = userId,
                CategorieId = categoryId,
                MontantLimite = amountLimit,
                DateDebut = startDate.Date,
                DateFin = endDate.Date
            });
            await db.SaveChangesAsync(ct);
        }

        public async Task DeleteBudgetAsync(Guid userId, Guid budgetId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var budget = await db.Budgets.FirstOrDefaultAsync(b => b.Id == budgetId && b.UtilisateurId == userId, ct);
            if (budget == null)
                return;

            db.Budgets.Remove(budget);
            await db.SaveChangesAsync(ct);
        }

        public async Task<List<SavingsGoalModel>> GetSavingsGoalsAsync(Guid userId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            return await db.ObjectifsEpargne.AsNoTracking()
                .Where(oe => oe.UtilisateurId == userId)
                .OrderByDescending(oe => oe.DateCreation)
                .Select(oe => new SavingsGoalModel
                {
                    Id = oe.Id,
                    Name = oe.Nom,
                    Description = oe.Description,
                    TargetAmount = oe.MontantCible,
                    Deadline = oe.DateLimite,
                    CreatedAt = oe.DateCreation,
                    Status = oe.Statut,
                    AccumulatedAmount = oe.ContributionsEpargne.Select(ce => (decimal?)ce.Montant).Sum() ?? 0m
                })
                .ToListAsync(ct);
        }

        public async Task AddSavingsGoalAsync(Guid userId, string name, decimal targetAmount, DateTime? deadline = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name) || targetAmount <= 0)
                return;

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            db.ObjectifsEpargne.Add(new ObjectifEpargneEntity
            {
                Id = Guid.NewGuid(),
                UtilisateurId = userId,
                Nom = name.Trim(),
                MontantCible = targetAmount,
                DateLimite = deadline,
                DateCreation = DateTimeOffset.Now,
                Statut = 0
            });
            await db.SaveChangesAsync(ct);
        }

        public async Task AddContributionAsync(Guid userId, Guid goalId, decimal amount, string note = null, CancellationToken ct = default)
        {
            if (amount <= 0)
                return;

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            bool ownsGoal = await db.ObjectifsEpargne.AnyAsync(o => o.Id == goalId && o.UtilisateurId == userId, ct);
            if (!ownsGoal)
                return;

            db.ContributionsEpargne.Add(new ContributionEpargneEntity
            {
                Id = Guid.NewGuid(),
                ObjectifEpargneId = goalId,
                Montant = amount,
                DateContribution = DateTime.Today,
                Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim()
            });
            await db.SaveChangesAsync(ct);
        }

        public async Task DeleteSavingsGoalAsync(Guid userId, Guid goalId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var goal = await db.ObjectifsEpargne.FirstOrDefaultAsync(o => o.Id == goalId && o.UtilisateurId == userId, ct);
            if (goal == null)
                return;

            db.ObjectifsEpargne.Remove(goal);
            await db.SaveChangesAsync(ct);
        }

        public async Task<List<PlannedPaymentModel>> GetPlannedPaymentsAsync(Guid userId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            return await db.PaiementsPlanifies.AsNoTracking()
                .Where(pp => pp.UtilisateurId == userId)
                .OrderBy(pp => pp.DateEcheance)
                .Select(pp => new PlannedPaymentModel
                {
                    Id = pp.Id,
                    CategoryId = pp.CategorieId,
                    CategoryName = pp.Categorie.Nom,
                    Name = pp.Nom,
                    Amount = pp.Montant,
                    DueDate = pp.DateEcheance,
                    Status = pp.Statut,
                    TransactionId = pp.TransactionId
                })
                .ToListAsync(ct);
        }

        public async Task AddPlannedPaymentAsync(Guid userId, Guid categoryId, string name, decimal amount, DateTime dueDate, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name) || amount <= 0)
                return;

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            db.PaiementsPlanifies.Add(new PaiementPlanifieEntity
            {
                Id = Guid.NewGuid(),
                UtilisateurId = userId,
                CategorieId = categoryId,
                Nom = name.Trim(),
                Montant = amount,
                DateEcheance = dueDate.Date,
                Statut = 0
            });
            await db.SaveChangesAsync(ct);
        }

        /// <summary>
        /// Atomically confirms a planned payment inside an EF Core database transaction
        /// with idempotency key tracking and optimistic concurrency (VersionLigne).
        /// </summary>
        public async Task<(bool Success, string Message)> ConfirmPlannedPaymentAsync(
            Guid userId,
            Guid paymentId,
            Guid accountId,
            string idempotencyKey,
            CancellationToken ct = default)
        {
            const string operation = "ConfirmPlannedPayment";
            string requestHash = ComputeSha256($"{paymentId}:{accountId}");

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            try
            {
                var existingIdem = await db.EnregistrementsIdempotence.AsNoTracking()
                    .FirstOrDefaultAsync(i => i.UtilisateurId == userId && i.Operation == operation && i.Cle == idempotencyKey, ct);
                if (existingIdem != null)
                {
                    await tx.RollbackAsync(ct);
                    return existingIdem.EmpreinteRequete == requestHash
                        ? (true, "Paiement déjà confirmé (idempotent).")
                        : (false, "Conflit de clé d'idempotence.");
                }

                var payment = await db.PaiementsPlanifies
                    .FirstOrDefaultAsync(p => p.Id == paymentId && p.UtilisateurId == userId, ct);
                if (payment == null)
                {
                    await tx.RollbackAsync(ct);
                    return (false, "Paiement planifié introuvable.");
                }

                if (payment.Statut != 0)
                {
                    await tx.RollbackAsync(ct);
                    return (false, "Ce paiement a déjà été traité ou annulé.");
                }

                bool accountValid = await db.ComptesFinanciers.AnyAsync(
                    a => a.Id == accountId && a.UtilisateurId == userId && !a.EstArchive, ct);
                if (!accountValid)
                {
                    await tx.RollbackAsync(ct);
                    return (false, "Compte financier invalide ou archivé.");
                }

                var trx = new TransactionFinanciereEntity
                {
                    Id = Guid.NewGuid(),
                    CompteFinancierId = accountId,
                    CategorieId = payment.CategorieId,
                    Type = 1,
                    Montant = payment.Montant,
                    Description = payment.Nom,
                    DateTransaction = DateTime.Today,
                    DateCreation = DateTimeOffset.Now
                };
                db.TransactionsFinancieres.Add(trx);

                payment.Statut = 1;
                payment.TransactionId = trx.Id;

                db.EnregistrementsIdempotence.Add(new EnregistrementIdempotenceEntity
                {
                    Id = Guid.NewGuid(),
                    UtilisateurId = userId,
                    Operation = operation,
                    Cle = idempotencyKey,
                    EmpreinteRequete = requestHash,
                    CodeStatutReponse = 201,
                    CorpsReponse = $"{{\"transactionId\":\"{trx.Id}\"}}",
                    DateCreation = DateTimeOffset.Now,
                    DateExpiration = DateTimeOffset.Now.AddHours(24)
                });

                await db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
                return (true, "Paiement confirmé et dépense enregistrée.");
            }
            catch (DbUpdateConcurrencyException)
            {
                await tx.RollbackAsync(ct);
                return (false, "Conflit de concurrence : le paiement a été modifié entre-temps.");
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

        public async Task CancelPlannedPaymentAsync(Guid userId, Guid paymentId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var payment = await db.PaiementsPlanifies
                .FirstOrDefaultAsync(p => p.Id == paymentId && p.UtilisateurId == userId && p.Statut == 0, ct);
            if (payment == null)
                return;

            payment.Statut = 2;
            await db.SaveChangesAsync(ct);
        }

        private static string ComputeSha256(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }
    }
}
