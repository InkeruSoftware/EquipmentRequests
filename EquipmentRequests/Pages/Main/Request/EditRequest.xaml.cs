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

namespace EquipmentRequests.Pages.Main
{
    /// <summary>
    /// Логика взаимодействия для EditRequest.xaml
    /// </summary>
    public partial class EditRequest : Page
    {
        private RequestViewModel CurrentRequest { get; set; }

        public EditRequest(RequestViewModel requestViewModel)
        {
            InitializeComponent();

            CurrentRequest = requestViewModel;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                foreach (var eq in db.Equipments)
                {
                    equipmentField.Items.Add(eq.Name);
                }

                foreach (var eq in db.Users.Where(u => u.RoleID == 3))
                {
                    executorField.Items.Add(eq.Login);
                }

                requestNumberField.Text = CurrentRequest.RequestNumber;
                addedDateField.Text = CurrentRequest.AddedDate;
                equipmentField.Text = CurrentRequest.EquipmentName;
                defectTypeField.Text = CurrentRequest.DefectType;
                problemDescriptionField.Text = CurrentRequest.ProblemDescription;
                clientField.Text = CurrentRequest.Client;
                executorField.Text = CurrentRequest.ExecutorName;
                statusField.Text = CurrentRequest.Status;
            }
        }

        private void Back(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}
