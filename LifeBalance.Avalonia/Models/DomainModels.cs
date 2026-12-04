using System;
using System.Collections.Generic;

namespace LifeBalance.Avalonia.Models
{
    public enum CategoryType
    {
        Income = 0,
        Expense = 1,
        Task = 2
    }

    public enum AccountType
    {
        Checking = 0,
        Cash = 1,
        Savings = 2
    }

    public enum TransactionType
    {
        Income = 0,
        Expense = 1
    }

    public enum PaymentStatus
    {
        Planned = 0,
        Paid = 1,
        Cancelled = 2
    }

    public enum HabitFrequency
    {
        Daily = 0,
        Weekly = 1,
        Monthly = 2
    }

    public enum TaskColumnStatus
    {
        Todo = 0,
        InProgress = 1,
        Completed = 2
    }

    public enum TaskPriority
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    public enum PersonalGoalStatus
    {
        Active = 0,
        Completed = 1,
        Paused = 2,
        Archived = 3
    }

    public sealed class OperationResult
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; } = string.Empty;

        public static OperationResult Ok(string message = "") => new OperationResult { Succeeded = true, Message = message };
        public static OperationResult Fail(string message) => new OperationResult { Succeeded = false, Message = message };
    }

    public sealed class OperationResult<T>
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; }

        public static OperationResult<T> Ok(T data, string message = "") => new OperationResult<T> { Succeeded = true, Data = data, Message = message };
        public static OperationResult<T> Fail(string message) => new OperationResult<T> { Succeeded = false, Message = message };
    }

    public sealed class UserAccount
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
    }

    public sealed class CategoryModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public int TypeValue { get; set; }
        public string TypeLabel => TypeValue switch
        {
            0 => "Revenu",
            1 => "Dépense",
            _ => "Tâche"
        };
    }

    public sealed class FinancialAccountModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public int TypeValue { get; set; }
        public string TypeLabel => TypeValue switch
        {
            0 => "Courant",
            1 => "Espèces",
            _ => "Épargne"
        };
        public decimal InitialBalance { get; set; }
        public decimal CurrentBalance { get; set; }
        public string Currency { get; set; } = "TND";
        public bool IsArchived { get; set; }
        public string StatusLabel => IsArchived ? "Archivé" : "Actif";
    }

    public sealed class FinancialTransactionModel
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public string AccountName { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int TypeValue { get; set; }
        public bool IsIncome => TypeValue == 0;
        public string TypeLabel => IsIncome ? "Revenu" : "Dépense";
        public decimal Amount { get; set; }
        public string FormattedAmount => IsIncome
            ? $"+{Amount:N3} TND"
            : $"-{Amount:N3} TND";
        public string Description { get; set; }
        public DateTime TransactionDate { get; set; }
        public string FormattedDate => TransactionDate.ToString("dd MMM yyyy");
        public DateTimeOffset CreatedAt { get; set; }
    }

    public sealed class BudgetModel
    {
        public Guid Id { get; set; }
        public Guid? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal AmountLimit { get; set; }
        public decimal Consumed { get; set; }
        public decimal Remaining => AmountLimit - Consumed;
        public double Percentage => AmountLimit > 0 ? Math.Min(100.0, (double)(Consumed / AmountLimit) * 100.0) : 0.0;
        public int RoundedPercentage => AmountLimit > 0 ? (int)Math.Round((double)(Consumed / AmountLimit) * 100.0) : 0;
        public bool IsNearLimit => Percentage >= 70.0 && Percentage < 100.0;
        public bool IsExceeded => Consumed > AmountLimit;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive => DateTime.Today >= StartDate.Date && DateTime.Today <= EndDate.Date;
        public bool IsUpcoming => DateTime.Today < StartDate.Date;
        public bool IsHistorical => DateTime.Today > EndDate.Date;
        public string PeriodStatusLabel => IsActive ? "Actif" : (IsUpcoming ? "À venir" : "Historique");
    }

    public sealed class SavingsGoalModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal AccumulatedAmount { get; set; }
        public decimal Remaining => TargetAmount - AccumulatedAmount;
        public double Percentage => TargetAmount > 0 ? Math.Min(100.0, (double)(AccumulatedAmount / TargetAmount) * 100.0) : 0.0;
        public int RoundedPercentage => TargetAmount > 0 ? (int)Math.Round((double)(AccumulatedAmount / TargetAmount) * 100.0) : 0;
        public DateTime? Deadline { get; set; }
        public string DeadlineText => Deadline.HasValue ? $"objectif {Deadline.Value:dd MMM}" : "sans échéance";
        public DateTimeOffset CreatedAt { get; set; }
        public int Status { get; set; }
        public string StatusLabel => Status == 0 ? "Actif" : (Status == 1 ? "Atteint" : "Archivé");
    }

    public sealed class PlannedPaymentModel
    {
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public string DueDateText => DueDate.ToString("dd MMM");
        public int Status { get; set; }
        public Guid? TransactionId { get; set; }
        public bool IsPlanned => Status == 0;
        public bool IsPaid => Status == 1;
        public bool IsCancelled => Status == 2;
        public bool IsDue => IsPlanned && DueDate.Date <= DateTime.Today;
        public string StatusLabel => Status switch
        {
            0 => IsDue ? "Due" : "Planifié",
            1 => "Payé",
            _ => "Annulé"
        };
    }

    public sealed class TaskBoardModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }

    public sealed class TaskColumnModel
    {
        public Guid Id { get; set; }
        public Guid BoardId { get; set; }
        public string Name { get; set; }
        public int Position { get; set; }
        public TaskColumnStatus Status { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsProtectedDefault =>
            string.Equals(Name, "À faire", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(Name, "En cours", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(Name, "Terminé", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(Name, "Terminée", StringComparison.OrdinalIgnoreCase);
        public bool IsDeletable => !IsProtectedDefault;
        public List<TaskItemModel> Tasks { get; set; } = new List<TaskItemModel>();
    }

    public sealed class TaskItemModel
    {
        public Guid Id { get; set; }
        public Guid ColumnId { get; set; }
        public string ColumnName { get; set; }
        public Guid? CategoryId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }
        public string PriorityLabel => Priority switch
        {
            2 => "Haute",
            1 => "Moyenne",
            _ => "Basse"
        };
        public DateTime? DueDate { get; set; }
        public string DueDateText => DueDate.HasValue ? DueDate.Value.ToString("dd MMM") : "—";
        public int? EstimatedDurationMinutes { get; set; }
        public int Position { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? CompletedAt { get; set; }
        public bool IsCompleted => CompletedAt.HasValue;
        public string LinkedGoalName { get; set; }
        public bool HasLinkedGoal => !string.IsNullOrWhiteSpace(LinkedGoalName);
    }

    public sealed class PersonalGoalModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime? TargetDate { get; set; }
        public string TargetDateText => TargetDate.HasValue ? TargetDate.Value.ToString("dd MMM yyyy") : "Aucune date";
        public int Status { get; set; }
        public string StatusLabel => Status switch
        {
            0 => IsOverdue ? "En retard" : "En cours",
            1 => "Atteint",
            2 => "En pause",
            _ => "Archivé"
        };
        public int LinkedTasksCount { get; set; }
        public int CompletedTasksCount { get; set; }
        public double ProgressPercentage => LinkedTasksCount > 0 ? Math.Round((double)CompletedTasksCount / LinkedTasksCount * 100.0, 1) : 0.0;
        public bool IsOverdue => Status == 0 && TargetDate.HasValue && TargetDate.Value.Date < DateTime.Today;
    }

    public sealed class GoalTaskLinkItem
    {
        public Guid TaskId { get; set; }
        public string Title { get; set; }
        public string ColumnName { get; set; }
        public bool IsLinked { get; set; }
    }

    public sealed class HabitModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Frequency { get; set; }
        public string FrequencyLabel => Frequency switch
        {
            0 => "Quotidienne",
            1 => "Hebdomadaire",
            _ => "Mensuelle"
        };
        public DateTime StartDate { get; set; }
        public bool IsActive { get; set; }
        public int TotalCompletions { get; set; }
        public int CurrentStreak { get; set; }
        public bool CompletedToday { get; set; }
        public bool[] WeekCompletions { get; set; } = new bool[7];
    }

    public sealed class DashboardSummaryModel
    {
        public int ActiveTasksCount { get; set; }
        public int OverdueTasksCount { get; set; }
        public int UpcomingTasksCount { get; set; }
        public int ActiveHabitsCount { get; set; }
        public decimal TotalBalance { get; set; }
        public int ActiveAccountsCount { get; set; }
        public int ActiveBudgetsCount { get; set; }
        public decimal MonthlyIncome { get; set; }
        public int MonthlyIncomeCount { get; set; }
        public decimal MonthlyExpense { get; set; }
        public int MonthlyExpenseCount { get; set; }
        public decimal TotalSavings { get; set; }
        public int ActiveSavingsGoalsCount { get; set; }
        public List<TaskItemModel> RecentTasks { get; set; } = new List<TaskItemModel>();
        public List<BudgetModel> CurrentBudgets { get; set; } = new List<BudgetModel>();
        public List<SavingsGoalModel> SavingsGoals { get; set; } = new List<SavingsGoalModel>();
        public List<FinancialTransactionModel> RecentTransactions { get; set; } = new List<FinancialTransactionModel>();
        public List<PlannedPaymentModel> UpcomingPayments { get; set; } = new List<PlannedPaymentModel>();
    }
}
