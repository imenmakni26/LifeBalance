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
        }

        public ObservableCollection<PersonalGoalModel> Goals { get; } = new ObservableCollection<PersonalGoalModel>();

        public string GoalName { get => _goalName; set => SetProperty(ref _goalName, value); }
        public string GoalDescription { get => _goalDescription; set => SetProperty(ref _goalDescription, value); }
        public DateTimeOffset? TargetDate { get => _targetDate; set => SetProperty(ref _targetDate, value); }
        public bool HasNoGoals => Goals.Count == 0;

        public AsyncRelayCommand RefreshCommand { get; }
        public AsyncRelayCommand AddGoalCommand { get; }
        public AsyncRelayCommand<PersonalGoalModel> MarkCompletedCommand { get; }
        public AsyncRelayCommand<PersonalGoalModel> MarkInProgressCommand { get; }
        public AsyncRelayCommand<PersonalGoalModel> DeleteGoalCommand { get; }

        public async Task LoadAsync()
        {
            if (!_sessionService.IsAuthenticated)
                return;

            IsBusy = true;
            try
            {
                var items = await _goalService.GetGoalsAsync(_sessionService.UserId);
                Goals.Clear();
                foreach (var g in items) Goals.Add(g);
                RaisePropertyChanged(nameof(HasNoGoals));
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
    }
}
