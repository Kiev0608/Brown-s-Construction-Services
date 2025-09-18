using System.Collections.Generic;
using BCSApp.Models;

namespace BCSApp.Data
{
    public class InMemoryDb
    {
        public static List<User> Users = new List<User>
        {
            new User { Username = "admin", Password = "admin", Role = "Admin"},
            new User { Username = "pm", Password = "pm", Role = "ProjectManager"},
            new User { Username = "client", Password = "client", Role = "Client"},
            new User { Username = "contractor", Password = "contractor", Role = "Contractor"}
        };

        public static List<MaintenanceRequest> Requests = new List<MaintenanceRequest>();
    }

}
