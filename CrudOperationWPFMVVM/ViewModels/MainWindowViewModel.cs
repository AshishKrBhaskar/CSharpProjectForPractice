using CrudOperationWPFMVVM.Commands;
using CrudOperationWPFMVVM.Models;
using CrudOperationWPFMVVM.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media;

namespace CrudOperationWPFMVVM.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private readonly IThemeService _themeService;

        private Person _selectedPerson;
        private Person _currentPerson;
        private string _statusMessage;

        public ObservableCollection<Person> People { get; }

        public Person SelectedPerson
        {
            get => _selectedPerson;
            set
            {
                SetProperty(ref _selectedPerson, value);
                if (value != null)
                {
                    CurrentPerson = new Person
                    {
                        Id = value.Id,
                        FirstName = value.FirstName,
                        LastName = value.LastName,
                        Email = value.Email,
                        Age = value.Age,
                        DateCreated = value.DateCreated
                    };
                }
            }
        }

        public Person CurrentPerson
        {
            get => _currentPerson;
            set => SetProperty(ref _currentPerson, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand ChangeThemeCommand { get; }

        public MainWindowViewModel() : this(new DataService(), new ThemeService()) { }

        public MainWindowViewModel(IDataService dataService, IThemeService themeService)
        {
            _dataService = dataService;
            _themeService = themeService;

            People = _dataService.GetAllPeople();
            CurrentPerson = new Person();

            AddCommand = new RelayCommand(_ => ExecuteAdd(), _ => CanExecuteAdd());
            UpdateCommand = new RelayCommand(_ => ExecuteUpdate(), _ => CanExecuteUpdate());
            DeleteCommand = new RelayCommand(_ => ExecuteDelete(), _ => CanExecuteDelete());
            ClearCommand = new RelayCommand(_ => ExecuteClear());
            ChangeThemeCommand = new RelayCommand<Color>(ExecuteChangeTheme);
        }

        private bool CanExecuteAdd() => !string.IsNullOrWhiteSpace(CurrentPerson?.FirstName) &&
                                        !string.IsNullOrWhiteSpace(CurrentPerson?.LastName);

        private void ExecuteAdd()
        {
            if (CanExecuteAdd())
            {
                _dataService.AddPerson(new Person
                {
                    FirstName = CurrentPerson.FirstName,
                    LastName = CurrentPerson.LastName,
                    Email = CurrentPerson.Email,
                    Age = CurrentPerson.Age
                });
                StatusMessage = $"✓ Person '{CurrentPerson.FirstName} {CurrentPerson.LastName}' added successfully!";
                ExecuteClear();
            }
        }

        private bool CanExecuteUpdate() => SelectedPerson != null &&
                                          !string.IsNullOrWhiteSpace(CurrentPerson?.FirstName) &&
                                          !string.IsNullOrWhiteSpace(CurrentPerson?.LastName);

        private void ExecuteUpdate()
        {
            if (CanExecuteUpdate())
            {
                _dataService.UpdatePerson(CurrentPerson);
                StatusMessage = $"✓ Person '{CurrentPerson.FirstName} {CurrentPerson.LastName}' updated successfully!";
                SelectedPerson = null;
                ExecuteClear();
            }
        }

        private bool CanExecuteDelete() => SelectedPerson != null;

        private void ExecuteDelete()
        {
            if (CanExecuteDelete())
            {
                var name = $"{_selectedPerson.FirstName} {_selectedPerson.LastName}";
                _dataService.DeletePerson(SelectedPerson.Id);
                StatusMessage = $"✓ Person '{name}' deleted successfully!";
                SelectedPerson = null;
                ExecuteClear();
            }
        }

        private void ExecuteClear()
        {
            CurrentPerson = new Person();
            SelectedPerson = null;
        }

        private void ExecuteChangeTheme(Color color)
        {
            _themeService.PrimaryColor = color;
        }
    }
}