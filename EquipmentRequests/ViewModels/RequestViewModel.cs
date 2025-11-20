using EquipmentRequests.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentRequests.ViewModels
{

    public class RequestViewModel
    {
        public int ID { get; set; }
        public string RequestNumber { get; set; }
        public string AddedDate { get; set; }
        public string EquipmentName { get; set; }
        public string DefectType { get; set; }
        public string ProblemDescription { get; set; }
        public string Client { get; set; }
        public string ExecutorName { get; set; }
        public string Status { get; set; }

        public static List<RequestViewModel> GetRequestViewModels(List<Request> requests)
        {
            List<RequestViewModel> viewModels = new List<RequestViewModel>();

            foreach (var request in requests)
            {
                var viewModel = new RequestViewModel
                {
                    ID = request.ID,
                    RequestNumber = request.RequestNumber,
                    AddedDate = request.AddedDate.Value.ToShortDateString(),
                    EquipmentName = request.Equipment?.Name,
                    DefectType = request.DefectType,
                    ProblemDescription = request.ProblemDescription,
                    Client = request.Client,
                    ExecutorName = request.User?.Login,
                    Status = request.Status
                };

                viewModels.Add(viewModel);
            }

            return viewModels;
        }
    }

}
