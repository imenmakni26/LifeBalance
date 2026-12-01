using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace LifeBalance.Avalonia.Views.Shared.Components
{
    public partial class StatCard : UserControl
    {
        public static readonly StyledProperty<string> TitleProperty =
            AvaloniaProperty.Register<StatCard, string>(nameof(Title));

        public static readonly StyledProperty<string> ValueProperty =
            AvaloniaProperty.Register<StatCard, string>(nameof(Value));

        public static readonly StyledProperty<string> DetailProperty =
            AvaloniaProperty.Register<StatCard, string>(nameof(Detail));

        public static readonly StyledProperty<IBrush> AccentBrushProperty =
            AvaloniaProperty.Register<StatCard, IBrush>(nameof(AccentBrush), Brushes.DodgerBlue);

        public StatCard()
        {
            InitializeComponent();
            DataContext = this;
        }

        public string Title
        {
            get => GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public string Value
        {
            get => GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public string Detail
        {
            get => GetValue(DetailProperty);
            set => SetValue(DetailProperty, value);
        }

        public IBrush AccentBrush
        {
            get => GetValue(AccentBrushProperty);
            set => SetValue(AccentBrushProperty, value);
        }
    }
}
