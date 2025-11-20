using EquipmentRequests.Data;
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

namespace EquipmentRequests.Pages.Main.User
{
    /// <summary>
    /// Логика взаимодействия для AddUser.xaml
    /// </summary>
    public partial class AddUser : Page
    {
        public AddUser()
        {
            InitializeComponent();
        }

        private void CreateUser(object sender, RoutedEventArgs e)
        {
            string login = loginField.Text.Trim();
            string password = passField.Password.Trim();
            int roleID = 0;

            switch (roleField.Text)
            {
                case "Администратор":
                    roleID = 1;
                    break;
                case "Пользователь":
                    roleID = 2;
                    break;
                case "Работник":
                    roleID = 3;
                    break;
                case "Менеджер":
                    roleID = 4;
                    break;
                default:
                    MessageBox.Show("Выберите роль!");
                    break;
            }

            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                Data.User user = db.Users.FirstOrDefault(u => u.Login == login);

                if (user == null)
                {
                    db.Users.Add(new Data.User
                    {
                        Login = login,
                        Password = password,
                        RoleID = roleID
                    });
                    db.SaveChanges();

                    MessageBox.Show("Успешно!");
                    NavigationService.GoBack();
                }
                else
                    MessageBox.Show("Такой пользователь уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Back(object sender, RoutedEventArgs e) => NavigationService.GoBack();

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                foreach (var item in db.Roles)
                {
                    roleField.Items.Add(item.Name);
                }
            }
        }
    }
}
