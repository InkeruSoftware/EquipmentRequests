using EquipmentRequests.Data;
using EquipmentRequests.Pages.Main.Equipment;
using EquipmentRequests.Pages.Main.Feedback;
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
    /// Логика взаимодействия для AdminPanel.xaml
    /// </summary>
    public partial class AdminPanel : Page
    {
        private EquipmentRequests.Data.User CurrentUser { get; set; }

        public AdminPanel(EquipmentRequests.Data.User user)
        {
            InitializeComponent();

            CurrentUser = user;
        }

        private void GoUsers(object sender, RoutedEventArgs e) => NavigationService.Navigate(new UsersPage());
        private void GoRequests(object sender, RoutedEventArgs e) => NavigationService.Navigate(new MainPage(CurrentUser));
        private void GoFeedback(object sender, RoutedEventArgs e) => NavigationService.Navigate(new FeedbackPage());
        private void GoEquipment(object sender, RoutedEventArgs e) => NavigationService.Navigate(new EquipmentPage());
        private void Exit(object sender, RoutedEventArgs e) => NavigationService.Navigate(new MainPage(null));
    }
}
