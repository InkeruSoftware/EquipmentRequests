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

namespace EquipmentRequests.Pages.Main.Feedback
{
    /// <summary>
    /// Логика взаимодействия для FeedbackPage.xaml
    /// </summary>
    public partial class FeedbackPage : Page
    {
        private FeedbackViewModel CurrentFeedback { get; set; }
        public FeedbackPage()
        {
            InitializeComponent();
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void DeleteFeedback(object sender, RoutedEventArgs e)
        {
            if (CurrentFeedback != null)
            {
                if (MessageBox.Show("Вы точно хотите удалить этот отзыв?", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    using (TechnoserviceEntities db = new TechnoserviceEntities())
                    {
                        Data.Feedback feedback = db.Feedbacks.FirstOrDefault(f => f.ID == CurrentFeedback.ID);

                        if (feedback != null)
                        {
                            db.Feedbacks.Remove(feedback);
                            db.SaveChanges();

                            MessageBox.Show("Успешно удалено!");
                            NavigationService.Refresh();
                        }

                        feedbackList.ItemsSource = db.Feedbacks.ToList();
                    }
                }
            }
            else
                MessageBox.Show("Сначала выберите отзыв!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void feedbackList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CurrentFeedback = feedbackList.SelectedItem as FeedbackViewModel;
        }

        private void CreateFeedback(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddFeedback());
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                feedbackList.ItemsSource = FeedbackViewModel.GetFeedbackViewModels(db.Feedbacks.ToList());
            }
        }
    }
}
