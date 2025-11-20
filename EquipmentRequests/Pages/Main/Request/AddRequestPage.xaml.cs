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

namespace EquipmentRequests.Pages.Main
{
    /// <summary>
    /// Логика взаимодействия для AddRequestPage.xaml
    /// </summary>
    public partial class AddRequestPage : Page
    {
        public EquipmentRequests.Data.User CurrentUser { get; set; }
        public AddRequestPage(EquipmentRequests.Data.User user)
        {
            InitializeComponent();

            CurrentUser = user;
        }

        private void Back(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}
