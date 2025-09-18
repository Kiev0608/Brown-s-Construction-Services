using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // Add this using
using System.Linq;
using BCSApp.Data;
using BCSApp.Models;

namespace BCSApp.Controllers
{
    public class MaintenanceController : Controller
    {
        public ActionResult Index()
        {
            var user = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(user)) return RedirectToAction("Login", "Account");

            var userObj = Newtonsoft.Json.JsonConvert.DeserializeObject<User>(user);

            if (userObj.Role == "Client")
            {
                var clientRequests = InMemoryDb.Requests.Where(r => r.ClientName == userObj.Username).ToList();
                return View("ClientRequests", clientRequests);
            }

            return View("AllRequests", InMemoryDb.Requests);
        }

        public ActionResult Create()
        {
            var user = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(user)) return RedirectToAction("Login", "Account");

            var userObj = Newtonsoft.Json.JsonConvert.DeserializeObject<User>(user);
            if (userObj.Role != "Client") return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public ActionResult Create(string description)
        {
            var user = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(user)) return RedirectToAction("Login", "Account");

            var userObj = Newtonsoft.Json.JsonConvert.DeserializeObject<User>(user);
            if (userObj.Role != "Client") return RedirectToAction("Login", "Account");

            var newRequest = new MaintenanceRequest
            {
                Id = InMemoryDb.Requests.Count + 1,
                ClientName = userObj.Username,
                Description = description,
                Status = "Pending"
            };

            InMemoryDb.Requests.Add(newRequest);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult UpdateStatus(int id, string status)
        {
            var user = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(user)) return RedirectToAction("Login", "Account");

            var userObj = Newtonsoft.Json.JsonConvert.DeserializeObject<User>(user);
            if (userObj.Role != "Admin" && userObj.Role != "ProjectManager" && userObj.Role != "Contractor")
                return RedirectToAction("Login", "Account");

            var req = InMemoryDb.Requests.FirstOrDefault(r => r.Id == id);
            if (req != null) req.Status = status;

            return RedirectToAction("Index");
        }
    }
}