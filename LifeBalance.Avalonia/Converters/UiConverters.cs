using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace LifeBalance.Avalonia.Converters
{
    /// <summary>
    /// Converts task priority (0=Basse, 1=Moyenne, 2=Haute) to a semantic badge background brush.
    /// </summary>
    public sealed class PriorityBackgroundConverter : IValueConverter
    {
        public static readonly PriorityBackgroundConverter Instance = new PriorityBackgroundConverter();

        private static readonly IBrush LowBg = Brush.Parse("#D1FAE5");
        private static readonly IBrush MedBg = Brush.Parse("#FEF3C7");
        private static readonly IBrush HighBg = Brush.Parse("#FEE2E2");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is int p ? p switch { 2 => HighBg, 1 => MedBg, _ => LowBg } : MedBg;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts task priority (0=Basse, 1=Moyenne, 2=Haute) to a semantic badge foreground brush.
    /// </summary>
    public sealed class PriorityForegroundConverter : IValueConverter
    {
        public static readonly PriorityForegroundConverter Instance = new PriorityForegroundConverter();

        private static readonly IBrush LowFg = Brush.Parse("#047857");
        private static readonly IBrush MedFg = Brush.Parse("#B45309");
        private static readonly IBrush HighFg = Brush.Parse("#DC2626");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is int p ? p switch { 2 => HighFg, 1 => MedFg, _ => LowFg } : MedFg;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts a boolean IsIncome flag into green (income) or red (expense) foreground brush.
    /// </summary>
    public sealed class IncomeForegroundConverter : IValueConverter
    {
        public static readonly IncomeForegroundConverter Instance = new IncomeForegroundConverter();

        private static readonly IBrush IncomeFg = Brush.Parse("#059669");
        private static readonly IBrush ExpenseFg = Brush.Parse("#DC2626");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is true ? IncomeFg : ExpenseFg;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts a boolean IsIncome flag into soft green or soft red circular badge background.
    /// </summary>
    public sealed class IncomeBadgeBackgroundConverter : IValueConverter
    {
        public static readonly IncomeBadgeBackgroundConverter Instance = new IncomeBadgeBackgroundConverter();

        private static readonly IBrush IncomeBg = Brush.Parse("#D1FAE5");
        private static readonly IBrush ExpenseBg = Brush.Parse("#FEE2E2");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is true ? IncomeBg : ExpenseBg;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts a boolean IsIncome flag into a directional arrow symbol.
    /// </summary>
    public sealed class IncomeArrowConverter : IValueConverter
    {
        public static readonly IncomeArrowConverter Instance = new IncomeArrowConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is true ? "↓" : "↑";

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts budget usage percentage (0-100) into semantic progress bar color:
    /// blue (&lt; 70%), amber (70%-99%), or red (&gt;= 100%).
    /// </summary>
    public sealed class BudgetProgressBrushConverter : IValueConverter
    {
        public static readonly BudgetProgressBrushConverter Instance = new BudgetProgressBrushConverter();

        private static readonly IBrush NormalBrush = Brush.Parse("#2563EB");
        private static readonly IBrush WarningBrush = Brush.Parse("#F59E0B");
        private static readonly IBrush DangerBrush = Brush.Parse("#DC2626");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double pct)
            {
                if (pct >= 100.0) return DangerBrush;
                if (pct >= 70.0) return WarningBrush;
            }
            return NormalBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts boolean IsCompleted column flag to column dot color (Emerald for Done, Blue otherwise).
    /// </summary>
    public sealed class ColumnDotBrushConverter : IValueConverter
    {
        public static readonly ColumnDotBrushConverter Instance = new ColumnDotBrushConverter();

        private static readonly IBrush DoneBrush = Brush.Parse("#10B981");
        private static readonly IBrush ActiveBrush = Brush.Parse("#2563EB");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is true ? DoneBrush : ActiveBrush;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts CategoryType (0=Revenu, 1=Dépense, 2=Tâche) to badge background.
    /// </summary>
    public sealed class CategoryTypeBackgroundConverter : IValueConverter
    {
        public static readonly CategoryTypeBackgroundConverter Instance = new CategoryTypeBackgroundConverter();

        private static readonly IBrush IncomeBg = Brush.Parse("#D1FAE5");
        private static readonly IBrush ExpenseBg = Brush.Parse("#FEE2E2");
        private static readonly IBrush TaskBg = Brush.Parse("#DBEAFE");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is int t ? t switch { 0 => IncomeBg, 1 => ExpenseBg, _ => TaskBg } : TaskBg;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts CategoryType (0=Revenu, 1=Dépense, 2=Tâche) to badge foreground.
    /// </summary>
    public sealed class CategoryTypeForegroundConverter : IValueConverter
    {
        public static readonly CategoryTypeForegroundConverter Instance = new CategoryTypeForegroundConverter();

        private static readonly IBrush IncomeFg = Brush.Parse("#047857");
        private static readonly IBrush ExpenseFg = Brush.Parse("#DC2626");
        private static readonly IBrush TaskFg = Brush.Parse("#1D4ED8");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is int t ? t switch { 0 => IncomeFg, 1 => ExpenseFg, _ => TaskFg } : TaskFg;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts AccountType (0=Courant, 1=Espèces, 2=Épargne) to badge background.
    /// </summary>
    public sealed class AccountTypeBackgroundConverter : IValueConverter
    {
        public static readonly AccountTypeBackgroundConverter Instance = new AccountTypeBackgroundConverter();

        private static readonly IBrush CheckingBg = Brush.Parse("#CCFBF1");
        private static readonly IBrush CashBg = Brush.Parse("#FEF3C7");
        private static readonly IBrush SavingsBg = Brush.Parse("#DBEAFE");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is int t ? t switch { 2 => SavingsBg, 1 => CashBg, _ => CheckingBg } : CheckingBg;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts AccountType (0=Courant, 1=Espèces, 2=Épargne) to badge foreground.
    /// </summary>
    public sealed class AccountTypeForegroundConverter : IValueConverter
    {
        public static readonly AccountTypeForegroundConverter Instance = new AccountTypeForegroundConverter();

        private static readonly IBrush CheckingFg = Brush.Parse("#0F766E");
        private static readonly IBrush CashFg = Brush.Parse("#B45309");
        private static readonly IBrush SavingsFg = Brush.Parse("#1D4ED8");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is int t ? t switch { 2 => SavingsFg, 1 => CashFg, _ => CheckingFg } : CheckingFg;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts account StatusLabel ("Actif" vs "Archivé" / "Inactif") to badge background brush.
    /// </summary>
    public sealed class AccountStatusBackgroundConverter : IValueConverter
    {
        public static readonly AccountStatusBackgroundConverter Instance = new AccountStatusBackgroundConverter();

        private static readonly IBrush ActiveBg = Brush.Parse("#D1FAE5");
        private static readonly IBrush ArchivedBg = Brush.Parse("#E5E7EB");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status && IsArchivedOrInactive(status))
                return ArchivedBg;

            return ActiveBg;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();

        private static bool IsArchivedOrInactive(string status) =>
            status.Equals("Archivé", StringComparison.OrdinalIgnoreCase) ||
            status.Equals("Archive", StringComparison.OrdinalIgnoreCase) ||
            status.Equals("Inactif", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Converts account StatusLabel ("Actif" vs "Archivé" / "Inactif") to badge foreground brush.
    /// </summary>
    public sealed class AccountStatusForegroundConverter : IValueConverter
    {
        public static readonly AccountStatusForegroundConverter Instance = new AccountStatusForegroundConverter();

        private static readonly IBrush ActiveFg = Brush.Parse("#047857");
        private static readonly IBrush ArchivedFg = Brush.Parse("#374151");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status && IsArchivedOrInactive(status))
                return ArchivedFg;

            return ActiveFg;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();

        private static bool IsArchivedOrInactive(string status) =>
            status.Equals("Archivé", StringComparison.OrdinalIgnoreCase) ||
            status.Equals("Archive", StringComparison.OrdinalIgnoreCase) ||
            status.Equals("Inactif", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Converts habit frequency (0=Quotidienne, 1=Hebdomadaire, 2=Mensuelle) to badge background brush.
    /// </summary>
    public sealed class HabitFrequencyBackgroundConverter : IValueConverter
    {
        public static readonly HabitFrequencyBackgroundConverter Instance = new HabitFrequencyBackgroundConverter();

        private static readonly IBrush DailyBg = Brush.Parse("#DBEAFE");
        private static readonly IBrush WeeklyBg = Brush.Parse("#FEF3C7");
        private static readonly IBrush MonthlyBg = Brush.Parse("#EDE9FE");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int f)
            {
                return f switch
                {
                    2 => MonthlyBg,
                    1 => WeeklyBg,
                    _ => DailyBg
                };
            }

            if (value is string label)
            {
                var lower = label.Trim().ToLowerInvariant();
                if (lower.Contains("mensu")) return MonthlyBg;
                if (lower.Contains("hebdo")) return WeeklyBg;
            }

            return DailyBg;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts habit frequency (0=Quotidienne, 1=Hebdomadaire, 2=Mensuelle) to badge foreground brush.
    /// </summary>
    public sealed class HabitFrequencyForegroundConverter : IValueConverter
    {
        public static readonly HabitFrequencyForegroundConverter Instance = new HabitFrequencyForegroundConverter();

        private static readonly IBrush DailyFg = Brush.Parse("#1D4ED8");
        private static readonly IBrush WeeklyFg = Brush.Parse("#B45309");
        private static readonly IBrush MonthlyFg = Brush.Parse("#6D28D9");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int f)
            {
                return f switch
                {
                    2 => MonthlyFg,
                    1 => WeeklyFg,
                    _ => DailyFg
                };
            }

            if (value is string label)
            {
                var lower = label.Trim().ToLowerInvariant();
                if (lower.Contains("mensu")) return MonthlyFg;
                if (lower.Contains("hebdo")) return WeeklyFg;
            }

            return DailyFg;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Extracts the uppercase first character from a display name for circular avatars.
    /// </summary>
    public sealed class InitialConverter : IValueConverter
    {
        public static readonly InitialConverter Instance = new InitialConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var text = value?.ToString()?.Trim();
            return string.IsNullOrEmpty(text) ? "U" : text.Substring(0, 1).ToUpperInvariant();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts a password rule boolean state into green when satisfied or muted slate otherwise.
    /// </summary>
    public sealed class RuleColorConverter : IValueConverter
    {
        public static readonly RuleColorConverter Instance = new RuleColorConverter();

        private static readonly IBrush ValidBrush = Brush.Parse("#059669");
        private static readonly IBrush InvalidBrush = Brush.Parse("#64748B");

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is true ? ValidBrush : InvalidBrush;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }

    /// <summary>
    /// Converts a boolean state into SemiBold (when true) or Normal FontWeight.
    /// </summary>
    public sealed class BoolToFontWeightConverter : IValueConverter
    {
        public static readonly BoolToFontWeightConverter Instance = new BoolToFontWeightConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is true ? FontWeight.SemiBold : FontWeight.Normal;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }
}