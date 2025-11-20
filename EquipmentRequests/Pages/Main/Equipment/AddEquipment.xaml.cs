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
    /// Логика взаимодействия для AddEquipment.xaml
    /// </summary>
    public partial class AddEquipment : Page
    {
        public AddEquipment()
        {
            InitializeComponent();
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Create(object sender, RoutedEventArgs e)
        {
            string name = nameField.Text.ToLower().Trim();

            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                EquipmentRequests.Data.Equipment equipment = db.Equipments.FirstOrDefault(eq => eq.Name.ToLower() == name);

                if (equipment == null)
                {
                    db.Equipments.Add(new Data.Equipment
                    {
                        Name = name
                    });
                    db.SaveChanges();
                    MessageBox.Show("Успешно!");
                    NavigationService.GoBack();
                }
                else
                    MessageBox.Show("Такое оборудование уже имеется!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
