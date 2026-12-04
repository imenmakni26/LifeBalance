using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels.Productivity
{
    public sealed class TasksViewModel : ViewModelBase
    {
        private readonly ITaskBoardService _taskBoardService;
        private readonly IPersonalGoalService _goalService;
        private readonly IUserSessionService _sessionService;

        private TaskBoardModel _selectedBoard;
        private TaskItemModel _selectedTask;
        private string _taskTitle = string.Empty;
        private int _selectedPriority = 1;
        private DateTimeOffset? _taskDueDate;
        private PersonalGoalModel _selectedGoal;
        private string _newBoardName = string.Empty;
        private string _newColumnName = string.Empty;

        private int _totalTasksCount;
        private int _inProgressCount;
        private int _completedCount;
        private int _completedPercentage;
        private int _dueSoonCount;

        private TaskColumnModel _pendingDeleteColumn;
        private bool _isDeleteColumnConfirmVisible;
        private string _deleteColumnConfirmMessage = string.Empty;

        private string _searchText = string.Empty;
        private int _filterPriorityIndex;
        private System.Collections.Generic.List<TaskColumnModel> _allColumns = new System.Collections.Generic.List<TaskColumnModel>();

        public TasksViewModel()
            : this(AppServices.TaskBoards, AppServices.PersonalGoals, AppServices.Session)
        {
        }

        public TasksViewModel(
            ITaskBoardService taskBoardService,
            IPersonalGoalService goalService,
            IUserSessionService sessionService)
        {
            _taskBoardService = taskBoardService;
            _goalService = goalService;
            _sessionService = sessionService;

            RefreshCommand = new AsyncRelayCommand(LoadAsync);
            AddTaskCommand = new AsyncRelayCommand(AddTaskAsync);
            UpdateTaskCommand = new AsyncRelayCommand(UpdateTaskAsync);
            DeleteTaskCommand = new AsyncRelayCommand<TaskItemModel>(DeleteTaskAsync);
            MoveLeftCommand = new AsyncRelayCommand<TaskItemModel>(t => MoveTaskRelativeAsync(t, -1));
            MoveRightCommand = new AsyncRelayCommand<TaskItemModel>(t => MoveTaskRelativeAsync(t, +1));
            SelectTaskCommand = new RelayCommand<TaskItemModel>(SelectTask);
            CreateBoardCommand = new AsyncRelayCommand(CreateBoardAsync);
            AddColumnCommand = new AsyncRelayCommand(AddColumnAsync);
            RequestDeleteColumnCommand = new RelayCommand<TaskColumnModel>(RequestDeleteColumn);
            ConfirmDeleteColumnCommand = new AsyncRelayCommand(ConfirmDeleteColumnAsync);
            CancelDeleteColumnCommand = new RelayCommand(CancelDeleteColumn);
            ClearFiltersCommand = new RelayCommand(ClearFilters);
        }

        public ObservableCollection<TaskBoardModel> Boards { get; } = new ObservableCollection<TaskBoardModel>();
        public ObservableCollection<TaskColumnModel> Columns { get; } = new ObservableCollection<TaskColumnModel>();
        public ObservableCollection<PersonalGoalModel> AvailableGoals { get; } = new ObservableCollection<PersonalGoalModel>();

        public TaskBoardModel SelectedBoard
        {
            get => _selectedBoard;
            set
            {
                if (SetProperty(ref _selectedBoard, value) && value != null)
                {
                    _ = LoadColumnsAsync();
                }
            }
        }

        public TaskItemModel SelectedTask
        {
            get => _selectedTask;
            set => SetProperty(ref _selectedTask, value);
        }

        public string TaskTitle
        {
            get => _taskTitle;
            set => SetProperty(ref _taskTitle, value);
        }

        public int SelectedPriority
        {
            get => _selectedPriority;
            set => SetProperty(ref _selectedPriority, value);
        }

        public DateTimeOffset? TaskDueDate
        {
            get => _taskDueDate;
            set => SetProperty(ref _taskDueDate, value);
        }

        public PersonalGoalModel SelectedGoal
        {
            get => _selectedGoal;
            set => SetProperty(ref _selectedGoal, value);
        }

        public string NewBoardName
        {
            get => _newBoardName;
            set => SetProperty(ref _newBoardName, value);
        }

        public string NewColumnName
        {
            get => _newColumnName;
            set => SetProperty(ref _newColumnName, value);
        }

        public int TotalTasksCount { get => _totalTasksCount; private set => SetProperty(ref _totalTasksCount, value); }
        public int InProgressCount { get => _inProgressCount; private set => SetProperty(ref _inProgressCount, value); }
        public int CompletedCount { get => _completedCount; private set => SetProperty(ref _completedCount, value); }
        public int CompletedPercentage { get => _completedPercentage; private set => SetProperty(ref _completedPercentage, value); }
        public int DueSoonCount { get => _dueSoonCount; private set => SetProperty(ref _dueSoonCount, value); }

        public bool IsDeleteColumnConfirmVisible
        {
            get => _isDeleteColumnConfirmVisible;
            private set => SetProperty(ref _isDeleteColumnConfirmVisible, value);
        }

        public string DeleteColumnConfirmMessage
        {
            get => _deleteColumnConfirmMessage;
            private set => SetProperty(ref _deleteColumnConfirmMessage, value);
        }

        public AsyncRelayCommand RefreshCommand { get; }
        public AsyncRelayCommand AddTaskCommand { get; }
        public AsyncRelayCommand UpdateTaskCommand { get; }
        public AsyncRelayCommand<TaskItemModel> DeleteTaskCommand { get; }
        public AsyncRelayCommand<TaskItemModel> MoveLeftCommand { get; }
        public AsyncRelayCommand<TaskItemModel> MoveRightCommand { get; }
        public RelayCommand<TaskItemModel> SelectTaskCommand { get; }
        public AsyncRelayCommand CreateBoardCommand { get; }
        public AsyncRelayCommand AddColumnCommand { get; }
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    ApplyFilters();
            }
        }

        public int FilterPriorityIndex
        {
            get => _filterPriorityIndex;
            set
            {
                if (SetProperty(ref _filterPriorityIndex, value))
                    ApplyFilters();
            }
        }

        public RelayCommand ClearFiltersCommand { get; }
        public RelayCommand<TaskColumnModel> RequestDeleteColumnCommand { get; }
        public AsyncRelayCommand ConfirmDeleteColumnCommand { get; }
        public RelayCommand CancelDeleteColumnCommand { get; }

        public async Task MoveOrReorderTaskAsync(Guid taskId, Guid targetColumnId, int? targetIndex = null)
        {
            if (!_sessionService.IsAuthenticated)
                return;

            ClearStatus();
            await _taskBoardService.MoveOrReorderTaskAsync(_sessionService.UserId, taskId, targetColumnId, targetIndex);
            await LoadColumnsAsync();
        }

        public async Task LoadAsync()
        {
            if (!_sessionService.IsAuthenticated)
                return;

            ClearStatus();
            IsBusy = true;
            try
            {
                Guid? prevBoardId = SelectedBoard?.Id;

                var boards = await _taskBoardService.GetBoardsEnsuringDefaultAsync(_sessionService.UserId);
                Boards.Clear();
                foreach (var b in boards) Boards.Add(b);

                var goals = await _goalService.GetGoalsAsync(_sessionService.UserId);
                AvailableGoals.Clear();
                foreach (var g in goals) AvailableGoals.Add(g);

                _selectedBoard = boards.FirstOrDefault(b => b.Id == prevBoardId) ?? boards.FirstOrDefault();
                RaisePropertyChanged(nameof(SelectedBoard));

                await LoadColumnsAsync();
            }
            catch (Exception ex)
            {
                SetStatus("Erreur lors du chargement des tableaux : " + ex.Message, isError: true);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadColumnsAsync()
        {
            if (SelectedBoard == null || !_sessionService.IsAuthenticated)
                return;

            var rawCols = await _taskBoardService.GetColumnsWithTasksAsync(_sessionService.UserId, SelectedBoard.Id);

            var allTasks = rawCols.SelectMany(c => c.Tasks ?? Enumerable.Empty<TaskItemModel>()).ToList();
            TotalTasksCount = allTasks.Count;
            CompletedCount = rawCols.Where(c => c.IsCompleted).Sum(c => c.Tasks?.Count ?? 0);
            InProgressCount = rawCols.Where(c => !c.IsCompleted && c.Position > 0).Sum(c => c.Tasks?.Count ?? 0);
            CompletedPercentage = TotalTasksCount > 0 ? (int)Math.Round(CompletedCount * 100.0 / TotalTasksCount) : 0;

            DateTime horizon = DateTime.Today.AddDays(7);
            DueSoonCount = allTasks.Count(t => !t.IsCompleted && t.DueDate.HasValue && t.DueDate.Value.Date <= horizon);

            var displayCols = new System.Collections.Generic.List<TaskColumnModel>();
            TaskColumnModel mergedDoneColumn = null;

            foreach (var col in rawCols.OrderBy(c => c.Position))
            {
                string normalized = (col.Name ?? string.Empty).Trim().ToLowerInvariant();
                bool isDoneColumn = col.IsCompleted || normalized == "terminé" || normalized == "terminée";

                if (!isDoneColumn)
                {
                    displayCols.Add(col);
                    continue;
                }

                if (mergedDoneColumn == null)
                {
                    col.Name = "Terminée";
                    mergedDoneColumn = col;
                    displayCols.Add(col);
                }
                else if (col.Tasks != null)
                {
                    foreach (var task in col.Tasks)
                    {
                        if (!mergedDoneColumn.Tasks.Any(existing => existing.Id == task.Id))
                        {
                            mergedDoneColumn.Tasks.Add(task);
                        }
                    }
                }
            }

            _allColumns = displayCols;
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string q = SearchText?.Trim() ?? string.Empty;
            int? prio = FilterPriorityIndex switch
            {
                1 => 0,
                2 => 1,
                3 => 2,
                _ => null
            };

            Columns.Clear();
            foreach (var col in _allColumns)
            {
                Columns.Add(new TaskColumnModel
                {
                    Id = col.Id,
                    BoardId = col.BoardId,
                    Name = col.Name,
                    Position = col.Position,
                    IsCompleted = col.IsCompleted,
                    Tasks = (col.Tasks ?? Enumerable.Empty<TaskItemModel>())
                        .Where(t =>
                            (string.IsNullOrEmpty(q) ||
                             (t.Title?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                             (t.LinkedGoalName?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false)) &&
                            (!prio.HasValue || t.Priority == prio.Value))
                        .ToList()
                });
            }
        }

        private void ClearFilters()
        {
            _searchText = string.Empty;
            _filterPriorityIndex = 0;
            RaisePropertyChanged(nameof(SearchText));
            RaisePropertyChanged(nameof(FilterPriorityIndex));
            ApplyFilters();
        }
        private void SelectTask(TaskItemModel task)
        {
            if (task == null) return;
            SelectedTask = task;
            TaskTitle = task.Title;
            SelectedPriority = task.Priority;
            TaskDueDate = task.DueDate.HasValue ? new DateTimeOffset(task.DueDate.Value) : null;
        }

        private async Task AddTaskAsync()
        {
            if (SelectedBoard == null || Columns.Count == 0)
                return;

            if (string.IsNullOrWhiteSpace(TaskTitle))
            {
                SetStatus("Veuillez saisir le titre de la tâche.", isError: true);
                return;
            }

            ClearStatus();
            var targetCol = Columns.FirstOrDefault(c => !c.IsCompleted) ?? Columns.First();
            await _taskBoardService.AddTaskAsync(
                _sessionService.UserId,
                targetCol.Id,
                TaskTitle,
                SelectedPriority,
                TaskDueDate?.DateTime,
                SelectedGoal?.Id);

            TaskTitle = string.Empty;
            TaskDueDate = null;
            SelectedGoal = null;
            SelectedTask = null;
            await LoadColumnsAsync();
        }

        private async Task UpdateTaskAsync()
        {
            if (SelectedTask == null)
            {
                SetStatus("Sélectionnez une tâche à modifier.", isError: true);
                return;
            }

            if (string.IsNullOrWhiteSpace(TaskTitle))
            {
                SetStatus("Le titre de la tâche ne peut pas être vide.", isError: true);
                return;
            }

            ClearStatus();
            await _taskBoardService.UpdateTaskAsync(
                _sessionService.UserId,
                SelectedTask.Id,
                TaskTitle,
                SelectedPriority,
                TaskDueDate?.DateTime);

            SetStatus("Tâche mise à jour.");
            await LoadColumnsAsync();
        }

        private async Task DeleteTaskAsync(TaskItemModel task)
        {
            var target = task ?? SelectedTask;
            if (target == null) return;

            ClearStatus();
            await _taskBoardService.DeleteTaskAsync(_sessionService.UserId, target.Id);
            if (SelectedTask?.Id == target.Id)
            {
                SelectedTask = null;
                TaskTitle = string.Empty;
                TaskDueDate = null;
            }
            await LoadColumnsAsync();
        }

        private async Task MoveTaskRelativeAsync(TaskItemModel task, int offset)
        {
            if (task == null || Columns.Count == 0) return;

            int currentIndex = -1;
            for (int i = 0; i < Columns.Count; i++)
            {
                if (Columns[i].Id == task.ColumnId)
                {
                    currentIndex = i;
                    break;
                }
            }

            int targetIndex = currentIndex + offset;
            if (currentIndex < 0 || targetIndex < 0 || targetIndex >= Columns.Count)
                return;

            await _taskBoardService.MoveTaskToColumnAsync(_sessionService.UserId, task.Id, Columns[targetIndex].Id);
            await LoadColumnsAsync();
        }

        private async Task CreateBoardAsync()
        {
            if (string.IsNullOrWhiteSpace(NewBoardName))
                return;

            var created = await _taskBoardService.CreateBoardAsync(_sessionService.UserId, NewBoardName);
            NewBoardName = string.Empty;
            await LoadAsync();
            SelectedBoard = Boards.FirstOrDefault(b => b.Id == created.Id);
        }

        private async Task AddColumnAsync()
        {
            if (SelectedBoard == null || string.IsNullOrWhiteSpace(NewColumnName))
                return;

            await _taskBoardService.AddColumnAsync(_sessionService.UserId, SelectedBoard.Id, NewColumnName);
            NewColumnName = string.Empty;
            await LoadColumnsAsync();
        }

        private void RequestDeleteColumn(TaskColumnModel column)
        {
            if (column == null) return;
            if (column.IsProtectedDefault)
            {
                SetStatus("Les colonnes par défaut (À faire, En cours, Terminé) ne peuvent pas être supprimées.", isError: true);
                return;
            }

            _pendingDeleteColumn = column;
            int count = column.Tasks?.Count ?? 0;
            DeleteColumnConfirmMessage = count > 0
                ? $"La colonne « {column.Name} » contient {count} tâche(s). Elles seront déplacées vers « À faire » avant la suppression."
                : $"Voulez-vous vraiment supprimer la colonne « {column.Name} » ?";
            IsDeleteColumnConfirmVisible = true;
        }

        private async Task ConfirmDeleteColumnAsync()
        {
            if (_pendingDeleteColumn == null)
                return;

            Guid colId = _pendingDeleteColumn.Id;
            IsDeleteColumnConfirmVisible = false;
            _pendingDeleteColumn = null;

            var (success, message) = await _taskBoardService.DeleteCustomColumnAsync(_sessionService.UserId, colId);
            SetStatus(message, isError: !success);
            await LoadColumnsAsync();
        }

        private void CancelDeleteColumn()
        {
            _pendingDeleteColumn = null;
            IsDeleteColumnConfirmVisible = false;
        }
    }
}
