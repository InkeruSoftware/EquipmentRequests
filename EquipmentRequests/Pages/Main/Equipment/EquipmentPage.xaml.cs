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

namespace EquipmentRequests.Pages.Main.Equipment
{
    /// <summary>
    /// Логика взаимодействия для EquipmentPage.xaml
    /// </summary>
    public partial class EquipmentPage : Page
    {
        public EquipmentRequests.Data.Equipment CurrentEquipment { get; set; }
        public EquipmentPage()
        {
            InitializeComponent();
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void EditEquipment(object sender, RoutedEventArgs e)
        {
            if (CurrentEquipment != null)
            {
                NavigationService.Navigate(new EditEquipment(CurrentEquipment));
            }
            else
                MessageBox.Show("Сначала выберите оборудование!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void DeleteEquipment(object sender, RoutedEventArgs e)
        {
            if (CurrentEquipment != null)
            {
                if (MessageBox.Show("Вы точно хотите удалить это оборудование?", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    using (TechnoserviceEntities db = new TechnoserviceEntities())
                    {
                        Data.Equipment equipment = db.Equipments.FirstOrDefault(x => x.Name == CurrentEquipment.Name);

                        if (equipment != null)
                        {
                            db.Equipments.Remove(equipment);
                            db.SaveChanges();
                            MessageBox.Show("Успешно!");
                            equipmentList.ItemsSource = db.Equipments.ToList();
                        }
                        else
                            MessageBox.Show("Произошла непредвиденная ошибка.");
                    }
                }
            }
            else
                MessageBox.Show("Сначала выберите оборудование!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void Exit(object sender, RoutedEventArgs e) => NavigationService.Navigate(new MainPage(null));

        private void equipmentList_SelectionChanged(object sender, SelectionChangedEventArgs e) => CurrentEquipment = equipmentList.SelectedItem as EquipmentRequests.Data.Equipment;

        private void CreateEquipment(object sender, RoutedEventArgs e) => NavigationService.Navigate(new AddEquipment());

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                equipmentList.ItemsSource = db.Equipments.ToList();
            }
        }
    }
}
