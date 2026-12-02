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
}
