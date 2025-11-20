using EquipmentRequests.Data;
using EquipmentRequests.Pages.Main.User;
using EquipmentRequests.ViewModels;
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
using System.Xml.XPath;

namespace EquipmentRequests.Pages.Main
{
    /// <summary>
    /// Логика взаимодействия для UsersPage.xaml
    /// </summary>
    public partial class UsersPage : Page
    {
        private UserViewModel CurrentUser { get; set; }
        public UsersPage()
        {
            InitializeComponent();
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void EditUser(object sender, RoutedEventArgs e)
        {
            if (CurrentUser != null)
                NavigationService.Navigate(new EditUserPage(CurrentUser));
            else
                MessageBox.Show("Сначала выберите пользователя!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void DeleteUser(object sender, RoutedEventArgs e)
        {
            if (CurrentUser != null)
            {
                if (MessageBox.Show("Вы точно хотите удалить этого пользователя?", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    using (TechnoserviceEntities db = new TechnoserviceEntities())
                    {
                        Data.User user = db.Users.Find(CurrentUser.ID);

                        if (user != null)
                        {
                            db.Users.Remove(user);
                            db.SaveChanges();

                            MessageBox.Show("Успешно удалено!");
                            NavigationService.Refresh();
                        }
                    }
                }
            }
            else
                MessageBox.Show("Сначала выберите пользователя!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void Exit(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MainPage(null));
        }

        private void usersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CurrentUser = usersList.SelectedItem as UserViewModel;
        }

        private void CreateUser(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddUser());
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                usersList.ItemsSource = UserViewModel.GetUserViewModels(db.Users.ToList());
            }
        }
    }
}
