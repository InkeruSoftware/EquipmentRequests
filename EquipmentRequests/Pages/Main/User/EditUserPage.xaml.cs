using EquipmentRequests.Data;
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

namespace EquipmentRequests.Pages.Main.User
{
    /// <summary>
    /// Логика взаимодействия для EditUser.xaml
    /// </summary>
    public partial class EditUserPage : Page
    {
        private UserViewModel CurrentUser { get; set; }
        public EditUserPage(UserViewModel user)
        {
            InitializeComponent();

            CurrentUser = user;
        }

        private void Back(object sender, RoutedEventArgs e) => NavigationService.GoBack();

        private void Edit(object sender, RoutedEventArgs e)
        {
            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                Data.User user = db.Users.Find(CurrentUser.ID);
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

                if (user != null)
                {
                    user.Login = loginField.Text.Trim();
                    user.Password = passField.Password.Trim();
                    user.RoleID = roleID;

                    db.SaveChanges();

                    MessageBox.Show("Успешно!");
                    NavigationService.GoBack();
                }

                else
                    MessageBox.Show("Произошла непредвиденная ошибка.");
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            loginField.Text = CurrentUser.Login;
            passField.Password = CurrentUser.Password;
            
            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                foreach (var role in db.Roles)
                {
                    roleField.Items.Add(role.Name);
                }

                roleField.SelectedValue = CurrentUser.RoleName;
            }
        }
    }
}
