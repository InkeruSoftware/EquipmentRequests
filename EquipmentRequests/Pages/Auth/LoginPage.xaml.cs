using EquipmentRequests.Data;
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

namespace EquipmentRequests.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Login(object sender, RoutedEventArgs e)
        {
            string login = loginField.Text.ToLower().Trim();
            string password = passField.Password.Trim();

            if (login != string.Empty || password != string.Empty)
            {
                using (TechnoserviceEntities db  = new TechnoserviceEntities())
                {
                    User user = db.Users.FirstOrDefault(x => x.Login.ToLower() == login && x.Password == password);

                    if (user != null)
                    {
                        switch (user.RoleID)
                        {
                            case 1:
                                NavigationService.Navigate(new AdminPanel(user));
                                break;
                            default:
                                NavigationService.Navigate(new MainPage(user));
                                break;
                        }

                    }
                    else
                    {
                        MessageBox.Show("Пользователь не найден, проверьте данные!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Заполните все поля!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Back(object sender, RoutedEventArgs e) => NavigationService.GoBack();
        
    }
}
