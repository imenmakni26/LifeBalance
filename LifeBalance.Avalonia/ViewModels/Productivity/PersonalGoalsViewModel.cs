using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels.Productivity
{
    public sealed class PersonalGoalsViewModel : ViewModelBase
    {
        private readonly IPersonalGoalService _goalService;
        private readonly IUserSessionService _sessionService;

        private string _goalName = string.Empty;
        private string _goalDescription = string.Empty;
        private DateTimeOffset? _targetDate;
        private PersonalGoalModel _managingGoal;
        private bool _isManageTasksVisible;
        private string _searchText = string.Empty;
        private int _filterStatusIndex;
        private System.Collections.Generic.List<PersonalGoalModel> _allGoals = new System.Collections.Generic.List<PersonalGoalModel>();

        public PersonalGoalsViewModel()
            : this(AppServices.PersonalGoals, AppServices.Session)
        {
        }

        public PersonalGoalsViewModel(IPersonalGoalService goalService, IUserSessionService sessionService)
        {
            _goalService = goalService;
            _sessionService = sessionService;

            RefreshCommand = new AsyncRelayCommand(LoadAsync);
            AddGoalCommand = new AsyncRelayCommand(AddGoalAsync);
            MarkCompletedCommand = new AsyncRelayCommand<PersonalGoalModel>(g => UpdateStatusAsync(g, 1));
            MarkInProgressCommand = new AsyncRelayCommand<PersonalGoalModel>(g => UpdateStatusAsync(g, 0));
            DeleteGoalCommand = new AsyncRelayCommand<PersonalGoalModel>(DeleteGoalAsync);
            OpenManageTasksCommand = new AsyncRelayCommand<PersonalGoalModel>(OpenManageTasksAsync);
            CloseManageTasksCommand = new RelayCommand(CloseManageTasks);
            ToggleTaskLinkCommand = new AsyncRelayCommand<GoalTaskLinkItem>(ToggleTaskLinkAsync);
            ClearFiltersCommand = new RelayCommand(ClearFilters);
        }

        public ObservableCollection<PersonalGoalModel> Goals { get; } = new ObservableCollection<PersonalGoalModel>();
        public ObservableCollection<GoalTaskLinkItem> GoalTaskItems { get; } = new ObservableCollection<GoalTaskLinkItem>();

        public string GoalName { get => _goalName; set => SetProperty(ref _goalName, value); }
        public string GoalDescription { get => _goalDescription; set => SetProperty(ref _goalDescription, value); }
        public DateTimeOffset? TargetDate { get => _targetDate; set => SetProperty(ref _targetDate, value); }
        public PersonalGoalModel ManagingGoal { get => _managingGoal; private set => SetProperty(ref _managingGoal, value); }
        public bool IsManageTasksVisible { get => _isManageTasksVisible; private set => SetProperty(ref _isManageTasksVisible, value); }
        public bool HasNoGoals => Goals.Count == 0;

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

        public RelayCommand ClearFiltersCommand { get; }
        public AsyncRelayCommand RefreshCommand { get; }
        public AsyncRelayCommand AddGoalCommand { get; }
        public AsyncRelayCommand<PersonalGoalModel> MarkCompletedCommand { get; }
        public AsyncRelayCommand<PersonalGoalModel> MarkInProgressCommand { get; }
        public AsyncRelayCommand<PersonalGoalModel> DeleteGoalCommand { get; }
        public AsyncRelayCommand<PersonalGoalModel> OpenManageTasksCommand { get; }
        public RelayCommand CloseManageTasksCommand { get; }
        public AsyncRelayCommand<GoalTaskLinkItem> ToggleTaskLinkCommand { get; }

        public async Task LoadAsync()
        {
            if (!_sessionService.IsAuthenticated)
                return;

            IsBusy = true;
            try
            {
                _allGoals = await _goalService.GetGoalsAsync(_sessionService.UserId);
                ApplyFilters();
            }
            catch (Exception ex)
            {
                SetStatus("Erreur lors du chargement des objectifs : " + ex.Message, isError: true);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddGoalAsync()
        {
            if (string.IsNullOrWhiteSpace(GoalName))
            {
                SetStatus("Veuillez saisir le nom de l'objectif.", isError: true);
                return;
            }

            ClearStatus();
            await _goalService.AddGoalAsync(_sessionService.UserId, GoalName, GoalDescription, TargetDate?.DateTime);
            GoalName = string.Empty;
            GoalDescription = string.Empty;
            TargetDate = null;
            await LoadAsync();
        }

        private async Task UpdateStatusAsync(PersonalGoalModel goal, int status)
        {
            if (goal == null) return;
            await _goalService.UpdateStatusAsync(_sessionService.UserId, goal.Id, status);
            await LoadAsync();
        }

        private async Task DeleteGoalAsync(PersonalGoalModel goal)
        {
            if (goal == null) return;
            await _goalService.DeleteGoalAsync(_sessionService.UserId, goal.Id);
            await LoadAsync();
        }

        private async Task OpenManageTasksAsync(PersonalGoalModel goal)
        {
            if (goal == null) return;
            ManagingGoal = goal;
            var items = await _goalService.GetTasksForGoalAsync(_sessionService.UserId, goal.Id);
            GoalTaskItems.Clear();
            foreach (var item in items) GoalTaskItems.Add(item);
            IsManageTasksVisible = true;
        }

        private void CloseManageTasks()
        {
            IsManageTasksVisible = false;
            ManagingGoal = null;
        }

        private async Task ToggleTaskLinkAsync(GoalTaskLinkItem item)
        {
            if (item == null || ManagingGoal == null) return;
            await _goalService.SetTaskGoalLinkAsync(_sessionService.UserId, ManagingGoal.Id, item.TaskId, item.IsLinked);
            await LoadAsync();
        }

        private void ApplyFilters()
        {
            string q = SearchText?.Trim() ?? string.Empty;
            Goals.Clear();
            foreach (var g in _allGoals)
            {
                if (!string.IsNullOrEmpty(q) &&
                    !(g.Name?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) &&
                    !(g.Description?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false))
                    continue;
                if (FilterStatusIndex > 0 && g.Status != FilterStatusIndex - 1)
                    continue;
                Goals.Add(g);
            }
            RaisePropertyChanged(nameof(HasNoGoals));
        }

        private void ClearFilters()
        {
            _searchText = string.Empty;
            _filterStatusIndex = 0;
            RaisePropertyChanged(nameof(SearchText));
            RaisePropertyChanged(nameof(FilterStatusIndex));
            ApplyFilters();
        }
    }
}
