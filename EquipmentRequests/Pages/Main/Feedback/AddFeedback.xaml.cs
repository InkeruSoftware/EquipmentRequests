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
    /// Логика взаимодействия для AddFeedback.xaml
    /// </summary>
    public partial class AddFeedback : Page
    {
        public AddFeedback()
        {
            InitializeComponent();
        }

        private void ClientField_TextChanged(object sender, TextChangedEventArgs e)
        {
            string client = clientField.Text.ToLower().Trim();

            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                Request request = db.Requests.FirstOrDefault(r => r.Client.ToLower() == client);

                if (request != null)
                    requestNumberField.IsEnabled = true;
                else
                    requestNumberField.IsEnabled = false;
            }
        }
        private void Back(object sender, RoutedEventArgs e) => NavigationService.GoBack();

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                foreach (var r in db.Requests)
                {
                    requestNumberField.Items.Add(r.RequestNumber);
                }
            }
        }

        private void Create(object sender, RoutedEventArgs e)
        {
            string client = clientField.Text.Trim();
            double rating = ratingValue.Value;
            string comment = commentField.Text.Trim();

            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                Data.Request request = db.Requests.FirstOrDefault(r => r.RequestNumber == requestNumberField.Text);
                Data.Feedback feedback = db.Feedbacks.FirstOrDefault(f => f.Comment.ToLower() == comment.ToLower());

                if (feedback == null && request != null)
                {
                    db.Feedbacks.Add(new Data.Feedback
                    {
                        RequestID = request.ID,
                        Rating = (decimal)rating,
                        Comment = comment
                    });
                    db.SaveChanges();

                    MessageBox.Show("Успешно!");
                    NavigationService.GoBack();
                }
                else
                    MessageBox.Show("Такие значения уже есть в базе данных!");
            }
        }
    }
}
