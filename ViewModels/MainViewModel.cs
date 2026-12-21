using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using Project.Services.Command;

namespace Project.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private UserControl currentTab = new UserControl();
        public UserControl CurrentTab
        {
            get { return currentTab; }
            set
            {
                currentTab = value;
                OnPropertyChanged("CurrentTab");
            }
        }

        private string currentTabName = "Товары";
        public string CurrentTabName
        {
            get { return currentTabName; }
            set
            {
                currentTabName = value;
                OnPropertyChanged("CurrentTabName");
            }
        }

        private RelayCommand? showProductsCommand;
        public RelayCommand ShowProductsCommand
        {
            get
            {
                return showProductsCommand ??
                  (showProductsCommand = new RelayCommand(obj =>
                  {
                        CurrentTab = new Views.ProductsView();
                        CurrentTabName = "Товары";
                  }));
            }
        }
        
        private RelayCommand? showSalesCommand;
        public RelayCommand ShowSalesCommand
        {
            get
            {
                return showSalesCommand ??
                  (showSalesCommand = new RelayCommand(obj =>
                  {
                        CurrentTab = new Views.SalesView();
                        CurrentTabName = "Продажи";
                  }));
            }
        }

        private RelayCommand? showLeftoversCommand;
        public RelayCommand ShowLeftoversCommand
        {
            get
            {
                return showLeftoversCommand ??
                  (showLeftoversCommand = new RelayCommand(obj =>
                  {
                        CurrentTab = new Views.LeftoversView();
                        CurrentTabName = "Остатки";
                  }));
            }
        }
        
        private RelayCommand? showCategoriesCommand;
        public RelayCommand ShowCategoriesCommand
        {
            get
            {
                return showCategoriesCommand ??
                  (showCategoriesCommand = new RelayCommand(obj =>
                  {
                        CurrentTab = new Views.CategoriesView();
                        CurrentTabName = "Категории";
                  }));
            }
        }

        private RelayCommand? showStatisticsCommand;
        public RelayCommand ShowStatisticsCommand
        {
            get
            {
                return showStatisticsCommand ??
                  (showStatisticsCommand = new RelayCommand(obj =>
                  {
                        CurrentTab = new Views.StatisticsView();
                        CurrentTabName = "Статистика";
                  }));
            }
        }

        public MainViewModel()
        {
            CurrentTab = new Views.ProductsView();
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName]string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}