using EquipmentRequests.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentRequests.ViewModels
{
    public class FeedbackViewModel
    {
        public int ID { get; set; }
        public string RequestNumber { get; set; }
        public decimal Rating { get; set; }
        public string Client { get; set; }
        public string Comment { get; set; }

        public static List<FeedbackViewModel> GetFeedbackViewModels(List<Feedback> feedbacks)
        {
            List<FeedbackViewModel> viewModels = new List<FeedbackViewModel>();

            foreach (var feedback in feedbacks)
            {
                var viewModel = new FeedbackViewModel
                {
                    ID = feedback.ID,
                    RequestNumber = GetRequestNumber(feedback.RequestID),
                    Rating = (decimal)feedback.Rating,
                    Client = GetClient(feedback.RequestID),
                    Comment = feedback.Comment
                };

                viewModels.Add(viewModel);
            }

            return viewModels;
        }

        private static string GetRequestNumber(int? requestID)
        {
            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                Data.Request request = db.Requests.Find(requestID);

                return request.RequestNumber;
            }
        }

        private static string GetClient(int? requestID)
        {
            using (TechnoserviceEntities db = new TechnoserviceEntities())
            {
                Data.Request request = db.Requests.Find(requestID);

                return request.Client;
            }
        }
    }
}
