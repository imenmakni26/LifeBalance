using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels.Productivity
{
    public sealed class HabitsViewModel : ViewModelBase
    {
        private readonly IHabitService _habitService;
        private readonly IUserSessionService _sessionService;

        private string _habitName = string.Empty;
        private int _selectedFrequency;
        private HabitModel _selectedHabit;
        private string _weekRangeLabel = string.Empty;
        private string _searchText = string.Empty;
        private int _filterStatusIndex;
        private int _filterFrequencyIndex;
        private System.Collections.Generic.List<HabitModel> _allHabits = new System.Collections.Generic.List<HabitModel>();

        public HabitsViewModel()
            : this(AppServices.Habits, AppServices.Session)
        {
        }

        public HabitsViewModel(IHabitService habitService, IUserSessionService sessionService)
        {
            _habitService = habitService;
            _sessionService = sessionService;

            DateTime today = DateTime.Today;
            int diffToMonday = ((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            DateTime weekStart = today.AddDays(-diffToMonday);
            _weekRangeLabel = $"Semaine du {weekStart:dd MMM} au {weekStart.AddDays(6):dd MMM yyyy} · une ligne par jour réalisé";

            RefreshCommand = new AsyncRelayCommand(LoadAsync);
            AddHabitCommand = new AsyncRelayCommand(AddHabitAsync);
            ValidateTodayCommand = new AsyncRelayCommand<HabitModel>(ValidateTodayAsync);
            ToggleArchiveCommand = new AsyncRelayCommand<HabitModel>(ToggleArchiveAsync);
            DeleteHabitCommand = new AsyncRelayCommand<HabitModel>(DeleteHabitAsync);
            ClearFiltersCommand = new RelayCommand(ClearFilters);
        }

        public ObservableCollection<HabitModel> Habits { get; } = new ObservableCollection<HabitModel>();

        public string HabitName
        {
            get => _habitName;
            set => SetProperty(ref _habitName, value);
        }

        public int SelectedFrequency
        {
            get => _selectedFrequency;
            set => SetProperty(ref _selectedFrequency, value);
        }

        public HabitModel SelectedHabit
        {
            get => _selectedHabit;
            set => SetProperty(ref _selectedHabit, value);
        }

        public string WeekRangeLabel
        {
            get => _weekRangeLabel;
            private set => SetProperty(ref _weekRangeLabel, value);
        }

        public bool HasNoHabits => Habits.Count == 0;

        public string SearchText
        {
            get => _searchText;
            set { if (SetProperty(ref _searchText, value)) ApplyFilters(); }
        }

        public int FilterStatusIndex
        {
            get => _filterStatusIndex;
            set { if (SetProperty(ref _filterStatusIndex, value)) ApplyFilters(); }
        }

        public int FilterFrequencyIndex
        {
            get => _filterFrequencyIndex;
            set { if (SetProperty(ref _filterFrequencyIndex, value)) ApplyFilters(); }
        }

        public RelayCommand ClearFiltersCommand { get; }
        public AsyncRelayCommand RefreshCommand { get; }
        public AsyncRelayCommand AddHabitCommand { get; }
        public AsyncRelayCommand<HabitModel> ValidateTodayCommand { get; }
        public AsyncRelayCommand<HabitModel> ToggleArchiveCommand { get; }
        public AsyncRelayCommand<HabitModel> DeleteHabitCommand { get; }

        public async Task LoadAsync()
        {
            if (!_sessionService.IsAuthenticated)
                return;

            IsBusy = true;
            try
            {
                _allHabits = await _habitService.GetHabitsAsync(_sessionService.UserId);
                ApplyFilters();
            }
            catch (Exception ex)
            {
                SetStatus("Erreur lors du chargement des habitudes : " + ex.Message, isError: true);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddHabitAsync()
        {
            if (string.IsNullOrWhiteSpace(HabitName))
            {
                SetStatus("Veuillez saisir un nom d'habitude.", isError: true);
                return;
            }

            ClearStatus();
            await _habitService.AddHabitAsync(_sessionService.UserId, HabitName, SelectedFrequency);
            HabitName = string.Empty;
            await LoadAsync();
        }

        private async Task ValidateTodayAsync(HabitModel habit)
        {
            var target = habit ?? SelectedHabit;
            if (target == null)
            {
                SetStatus("Sélectionnez une habitude à valider.", isError: true);
                return;
            }

            bool added = await _habitService.ValidateTodayAsync(_sessionService.UserId, target.Id);
            if (!added)
                SetStatus("Cette habitude est déjà validée pour aujourd'hui.", isError: true);
            else
                SetStatus($"« {target.Name} » validée pour aujourd'hui !");

            await LoadAsync();
        }

        public async Task ToggleDayCompletionAsync(HabitModel habit, DateTime date)
        {
            if (habit == null) return;
            await _habitService.ToggleDayCompletionAsync(_sessionService.UserId, habit.Id, date);
            await LoadAsync();
        }

        private async Task ToggleArchiveAsync(HabitModel habit)
        {
            var target = habit ?? SelectedHabit;
            if (target == null) return;

            await _habitService.ToggleArchiveAsync(_sessionService.UserId, target.Id);
            await LoadAsync();
        }

        private async Task DeleteHabitAsync(HabitModel habit)
        {
            var target = habit ?? SelectedHabit;
            if (target == null) return;

            await _habitService.DeleteHabitAsync(_sessionService.UserId, target.Id);
            await LoadAsync();
        }

        private void ApplyFilters()
        {
            string q = SearchText?.Trim() ?? string.Empty;
            Habits.Clear();
            foreach (var h in _allHabits)
            {
                if (!string.IsNullOrEmpty(q) && !(h.Name?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false))
                    continue;
                if (FilterStatusIndex == 1 && !h.IsActive) continue;
                if (FilterStatusIndex == 2 && h.IsActive) continue;
                if (FilterFrequencyIndex > 0 && h.Frequency != FilterFrequencyIndex - 1) continue;
                Habits.Add(h);
            }
            RaisePropertyChanged(nameof(HasNoHabits));
        }

        private void ClearFilters()
        {
            _searchText = string.Empty;
            _filterStatusIndex = 0;
            _filterFrequencyIndex = 0;
            RaisePropertyChanged(nameof(SearchText));
            RaisePropertyChanged(nameof(FilterStatusIndex));
            RaisePropertyChanged(nameof(FilterFrequencyIndex));
            ApplyFilters();
        }
    }
}
