using EquipmentRequests.Data;
using EquipmentRequests.ViewModels;
using EquipmentRequests.Pages.Main;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EquipmentRequests.Pages.Main
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public EquipmentRequests.Data.User CurrentUser { get; set; }
        public RequestViewModel CurrentRequest { get; set; }
        public MainPage(EquipmentRequests.Data.User user)
        {
            InitializeComponent();

            CurrentUser = user;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateRequestList();

            if (CurrentUser != null)
            {
                switch (CurrentUser.RoleID)
                {
                    case 1:
                        authButton.Visibility = Visibility.Collapsed;
                        break;
                    case 2:
                    case 3:
                        editButton.Visibility = Visibility.Collapsed;
                        deleteButton.Visibility = Visibility.Collapsed;
                        authButton.Visibility = Visibility.Collapsed;
                        break;
                    case 4:
                        usersButton.Visibility = Visibility.Visible;
                        deleteButton.Visibility = Visibility.Collapsed;
                        authButton.Visibility = Visibility.Collapsed;
                        break;
                }
            }
            else
            {
                backButton.Visibility = Visibility.Collapsed;
                editButton.Visibility = Visibility.Collapsed;
                deleteButton.Visibility = Visibility.Collapsed;
                exitButton.Visibility = Visibility.Collapsed;
            }
        }

        private void UpdateRequestList()
        {
            string search = searchField.Text.ToLower();

            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                var requests = db.Requests.ToList();

                requests = requests.Where(r => r.RequestNumber.ToLower().Contains(search) ||
                r.AddedDate.Value.Date.ToString().Contains(search) || r.Equipment.Name.ToLower().Contains(search) || r.DefectType.ToLower().Contains(search) ||
                r.ProblemDescription.ToLower().Contains(search) || r.Client.ToLower().Contains(search) || r.User.Login.ToLower().Contains(search)
                ).ToList(); 

                switch (requestStatusField.SelectedIndex)
                {
                    case 1:
                        requests = requests.Where(r => r.Status == "Выполнено").ToList();
                        break;
                    case 2:
                        requests = requests.Where(r => r.Status == "В работе").ToList();
                        break;
                    case 3:
                        requests = requests.Where(r => r.Status == "В ожидании").ToList();
                        break;
                }

                requestList.ItemsSource = RequestViewModel.GetRequestViewModels(requests);
            }
        }

        private void Login(object sender, RoutedEventArgs e) => NavigationService.Navigate(new LoginPage());
        private void Exit(object sender, RoutedEventArgs e) => NavigationService.Navigate(new MainPage(null));

        private void Search(object sender, RoutedEventArgs e)
        {
            UpdateRequestList();
        }

        private void CreateRequest(object sender, RoutedEventArgs e) => NavigationService.Navigate(new AddRequestPage(CurrentUser));

        private void CreateFeedback(object sender, RoutedEventArgs e) => NavigationService.Navigate(new AddFeedback());

        private void EditRequest(object sender, RoutedEventArgs e)
        {
            if (CurrentRequest != null)
                NavigationService.Navigate(new EditRequest(CurrentRequest));
            else
                MessageBox.Show("Сначала выберите заявку!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void requestList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CurrentRequest = requestList.SelectedItem as RequestViewModel;
        }

        private void DeleteRequest(object sender, RoutedEventArgs e)
        {
            if (CurrentRequest != null)
            {
                if (MessageBox.Show("Вы точно хотите удалить эту заявку?", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    MessageBox.Show("Успешно удалено!");
                    UpdateRequestList();
                }
            }
            else
                MessageBox.Show("Сначала выберите заявку!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void Back(object sender, RoutedEventArgs e) => NavigationService.GoBack();

        private void GoUsers(object sender, RoutedEventArgs e) => NavigationService.Navigate(new UsersPage());
    }
}
