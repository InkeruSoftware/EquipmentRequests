using EquipmentRequests.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentRequests.ViewModels
{
    public class UserViewModel
    {
        public int ID { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string RoleName { get; set; }

        public static List<UserViewModel> GetUserViewModels(List<User> users)
        {
            List<UserViewModel> viewModels = new List<UserViewModel>();

            foreach (var user in users)
            {
                var viewModel = new UserViewModel
                {
                    ID = user.ID,
                    Login = user.Login,
                    Password = user.Password,
                    RoleName = user.Role.Name
                };

                viewModels.Add(viewModel);
            }

            return viewModels;
        }
    }
}
