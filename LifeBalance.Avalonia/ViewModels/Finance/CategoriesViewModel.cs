using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.Services;

namespace LifeBalance.Avalonia.ViewModels.Finance
{
    public sealed class CategoriesViewModel : ViewModelBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IUserSessionService _sessionService;

        private string _categoryName = string.Empty;
        private int _selectedCategoryType = 1;

        public CategoriesViewModel()
            : this(AppServices.Categories, AppServices.Session)
        {
        }

        public CategoriesViewModel(ICategoryService categoryService, IUserSessionService sessionService)
        {
            _categoryService = categoryService;
            _sessionService = sessionService;

            RefreshCommand = new AsyncRelayCommand(LoadAsync);
            AddCategoryCommand = new AsyncRelayCommand(AddCategoryAsync);
            DeleteCategoryCommand = new AsyncRelayCommand<CategoryModel>(DeleteCategoryAsync);
        }

        public ObservableCollection<CategoryModel> Categories { get; } = new ObservableCollection<CategoryModel>();

        public string CategoryName { get => _categoryName; set => SetProperty(ref _categoryName, value); }
        public int SelectedCategoryType { get => _selectedCategoryType; set => SetProperty(ref _selectedCategoryType, value); }
        public bool HasNoCategories => Categories.Count == 0;

        public AsyncRelayCommand RefreshCommand { get; }
        public AsyncRelayCommand AddCategoryCommand { get; }
        public AsyncRelayCommand<CategoryModel> DeleteCategoryCommand { get; }

        public async Task LoadAsync()
        {
            if (!_sessionService.IsAuthenticated)
                return;

            IsBusy = true;
            try
            {
                var items = await _categoryService.GetCategoriesAsync(_sessionService.UserId);
                Categories.Clear();
                foreach (var item in items) Categories.Add(item);
                RaisePropertyChanged(nameof(HasNoCategories));
            }
            catch (Exception ex)
            {
                SetStatus("Erreur lors du chargement des catégories : " + ex.Message, isError: true);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddCategoryAsync()
        {
            ClearStatus();
            var (added, message) = await _categoryService.AddCategoryAsync(_sessionService.UserId, CategoryName, SelectedCategoryType);
            if (!added)
            {
                SetStatus(message, isError: true);
                return;
            }

            CategoryName = string.Empty;
            SetStatus(message);
            await LoadAsync();
        }

        private async Task DeleteCategoryAsync(CategoryModel category)
        {
            if (category == null) return;
            var (deleted, message) = await _categoryService.DeleteCategoryAsync(_sessionService.UserId, category.Id);
            SetStatus(message, isError: !deleted);
            await LoadAsync();
        }
    }
}
