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
        Task<OperationResult> AddBudgetAsync(Guid userId, Guid? categoryId, decimal amountLimit, DateTime startDate, DateTime endDate, CancellationToken ct = default);
        Task DeleteBudgetAsync(Guid userId, Guid budgetId, CancellationToken ct = default);

        Task<List<SavingsGoalModel>> GetSavingsGoalsAsync(Guid userId, CancellationToken ct = default);
        Task AddSavingsGoalAsync(Guid userId, string name, decimal targetAmount, DateTime? deadline = null, CancellationToken ct = default);
        Task<OperationResult> AddContributionAsync(Guid userId, Guid goalId, decimal amount, string note = null, CancellationToken ct = default);
        Task DeleteSavingsGoalAsync(Guid userId, Guid goalId, CancellationToken ct = default);

        Task<List<PlannedPaymentModel>> GetPlannedPaymentsAsync(Guid userId, CancellationToken ct = default);
        Task<OperationResult> AddPlannedPaymentAsync(Guid userId, Guid categoryId, string name, decimal amount, DateTime dueDate, CancellationToken ct = default);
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

            if (budgets.Count == 0)
                return new List<BudgetModel>();

            DateTime minStart = budgets.Min(b => b.DateDebut);
            DateTime maxEnd = budgets.Max(b => b.DateFin);

            var expenseAggregates = await db.TransactionsFinancieres.AsNoTracking()
                .Where(tr => tr.CompteFinancier.UtilisateurId == userId &&
                             tr.Type == (int)TransactionType.Expense &&
                             tr.DateTransaction >= minStart &&
                             tr.DateTransaction <= maxEnd)
                .GroupBy(tr => new { tr.CategorieId, tr.DateTransaction })
                .Select(g => new { g.Key.CategorieId, g.Key.DateTransaction, Total = g.Sum(x => x.Montant) })
                .ToListAsync(ct);

            var result = new List<BudgetModel>(budgets.Count);
            foreach (var b in budgets)
            {
                decimal consumed = expenseAggregates
                    .Where(a => a.DateTransaction >= b.DateDebut &&
                                a.DateTransaction <= b.DateFin &&
                                (!b.CategorieId.HasValue || a.CategorieId == b.CategorieId.Value))
                    .Sum(a => a.Total);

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

        public async Task<OperationResult> AddBudgetAsync(Guid userId, Guid? categoryId, decimal amountLimit, DateTime startDate, DateTime endDate, CancellationToken ct = default)
        {
            if (amountLimit <= 0)
                return OperationResult.Fail("Le plafond du budget doit être strictement positif.");

            DateTime start = startDate.Date;
            DateTime end = endDate.Date;
            if (start > end)
                return OperationResult.Fail("La date de début doit être antérieure ou égale à la date de fin.");

            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            if (categoryId.HasValue)
            {
                var cat = await db.Categories.AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == categoryId.Value && c.UtilisateurId == userId, ct);
                if (cat == null)
                    return OperationResult.Fail("Catégorie introuvable.");
                if (cat.TypeCategorie != (int)CategoryType.Expense)
                    return OperationResult.Fail("Un budget ne peut être associé qu'à une catégorie de dépense.");
            }

            bool overlapping = await db.Budgets.AnyAsync(b =>
                b.UtilisateurId == userId &&
                b.CategorieId == categoryId &&
                b.DateDebut <= end &&
                b.DateFin >= start, ct);
            if (overlapping)
                return OperationResult.Fail("Un budget existe déjà pour cette catégorie sur cette période.");

            db.Budgets.Add(new BudgetEntity
            {
                Id = Guid.NewGuid(),
                UtilisateurId = userId,
                CategorieId = categoryId,
                MontantLimite = amountLimit,
                DateDebut = start,
                DateFin = end
            });
            await db.SaveChangesAsync(ct);
            return OperationResult.Ok("Budget créé.");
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

        public async Task<OperationResult> AddContributionAsync(Guid userId, Guid goalId, decimal amount, string note = null, CancellationToken ct = default)
        {
            if (amount <= 0)
                return OperationResult.Fail("Le montant de la contribution doit être strictement positif.");

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var goal = await db.ObjectifsEpargne
                .Include(o => o.ContributionsEpargne)
                .FirstOrDefaultAsync(o => o.Id == goalId && o.UtilisateurId == userId, ct);
            if (goal == null)
                return OperationResult.Fail("Objectif d'épargne introuvable.");

            if (goal.Statut == 2)
                return OperationResult.Fail("Impossible de contribuer à un objectif d'épargne archivé.");

            db.ContributionsEpargne.Add(new ContributionEpargneEntity
            {
                Id = Guid.NewGuid(),
                ObjectifEpargneId = goalId,
                Montant = amount,
                DateContribution = DateTime.Today,
                Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim()
            });

            decimal newTotal = goal.ContributionsEpargne.Sum(c => c.Montant) + amount;
            if (newTotal >= goal.MontantCible && goal.Statut == 0)
                goal.Statut = 1;

            await db.SaveChangesAsync(ct);
            return OperationResult.Ok("Contribution enregistrée.");
        }

        public async Task DeleteSavingsGoalAsync(Guid userId, Guid goalId, CancellationToken ct = default)
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var goal = await db.ObjectifsEpargne
                .Include(o => o.ContributionsEpargne)
                .FirstOrDefaultAsync(o => o.Id == goalId && o.UtilisateurId == userId, ct);
            if (goal == null)
                return;

            if (goal.ContributionsEpargne.Count > 0)
            {
                goal.Statut = 2; // Archive instead of destroying contribution history
                await db.SaveChangesAsync(ct);
                return;
            }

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

        public async Task<OperationResult> AddPlannedPaymentAsync(Guid userId, Guid categoryId, string name, decimal amount, DateTime dueDate, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return OperationResult.Fail("Le libellé du paiement est requis.");
            if (amount <= 0)
                return OperationResult.Fail("Le montant doit être strictement positif.");

            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            var category = await db.Categories.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == categoryId && c.UtilisateurId == userId, ct);
            if (category == null)
                return OperationResult.Fail("Catégorie introuvable.");
            if (category.TypeCategorie != (int)CategoryType.Expense)
                return OperationResult.Fail("Un paiement planifié doit être associé à une catégorie de dépense.");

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
            return OperationResult.Ok("Paiement planifié ajouté.");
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
                var existingIdem = await db.EnregistrementsIdempotence
                    .FirstOrDefaultAsync(i => i.UtilisateurId == userId && i.Operation == operation && i.Cle == idempotencyKey, ct);
                if (existingIdem != null)
                {
                    if (existingIdem.DateExpiration > DateTimeOffset.Now)
                    {
                        await tx.RollbackAsync(ct);
                        return existingIdem.EmpreinteRequete == requestHash
                            ? (true, "Paiement déjà confirmé (idempotent).")
                            : (false, "Conflit de clé d'idempotence.");
                    }

                    db.EnregistrementsIdempotence.Remove(existingIdem);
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
            catch (DbUpdateException)
            {
                await tx.RollbackAsync(ct);
                return (false, "Conflit de requête concurrente détecté.");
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
