using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using Project.Interfaces;
using Project.Models;
using Project.Services.Command;
using Project.Views;

namespace Project.ViewModels
{
    public class AddCategoryViewModel : INotifyPropertyChanged
    {
        private readonly IDialogService dialogService;
        private Category categoryToAdd = new Category();

        public AddCategoryViewModel(IDialogService dialogService)
        {
            this.dialogService = dialogService;
        }

        public Category CategoryToAdd
        {
            get => categoryToAdd;
            set
            {
                categoryToAdd = value;
                OnPropertyChanged();
            }
        }

        private RelayCommand? saveCategory;
        public RelayCommand SaveCategory
        {
            get
            {
                return saveCategory ?? (saveCategory = new RelayCommand(obj =>
                {
                    if (string.IsNullOrWhiteSpace(CategoryToAdd.Name))
                    {
                        dialogService.ShowError("Введите название категории.");
                        return;
                    }
                    Window? window = Application.Current.Windows.OfType<AddCategoryView>().FirstOrDefault();
                    if (window is not null)
                        window.DialogResult = true;
                }));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
