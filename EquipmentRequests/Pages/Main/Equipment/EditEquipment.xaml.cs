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
    /// Логика взаимодействия для EditEquipment.xaml
    /// </summary>
    public partial class EditEquipment : Page
    {
        private EquipmentRequests.Data.Equipment CurrentEquipment { get; set; }
        public EditEquipment(EquipmentRequests.Data.Equipment equipment)
        {
            InitializeComponent();

            CurrentEquipment = equipment;
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Edit(object sender, RoutedEventArgs e)
        {
            if (nameField.Text.Trim() != "")
            {
                using (TechnoserviceEntities db = new TechnoserviceEntities())
                {
                    Data.Equipment equipment = db.Equipments.FirstOrDefault(eq => eq.ID == CurrentEquipment.ID);

                    if (equipment != null)
                    {
                        equipment.Name = nameField.Text.Trim(); 
                        db.SaveChanges();
                        MessageBox.Show("Успешно!");
                        NavigationService.GoBack();
                    }
                    else
                    {
                        MessageBox.Show("Произошла непредвиденная ошибка.");
                    }
                }
            }
            else
                MessageBox.Show("Поле не может быть пустым!");
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            nameField.Text = CurrentEquipment.Name;
        }
    }
}
