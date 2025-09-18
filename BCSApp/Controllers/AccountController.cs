using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // Add this using
using System.Linq;
using BCSApp.Data;
using BCSApp.Models;
using Newtonsoft.Json;

namespace BCSApp.Controllers
{
	public class AccountController : Controller
	{
		public ActionResult Login() => View();

		[HttpPost]
		public ActionResult Login(string username, string password)
		{
			var user = InMemoryDb.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
			if (user != null)
			{
				// Store full user object as JSON for later role checks
				HttpContext.Session.SetString("User", JsonConvert.SerializeObject(user));
				return RedirectToAction("Dashboard", "Home");
			}
			ViewBag.Error = "Invalid credentials";
			return View();
		}

		public ActionResult Logout()
		{
			HttpContext.Session.Clear(); // Use HttpContext.Session
			return RedirectToAction("Login");
		}

		public ActionResult Register() => View();

		[HttpPost]
		public ActionResult Register(string username, string password, string role)
		{
			if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(role))
			{
				ViewBag.Error = "All fields are required.";
				return View();
			}

			if (InMemoryDb.Users.Any(u => u.Username == username))
			{
				ViewBag.Error = "Username already exists.";
				return View();
			}

			var newUser = new User { Username = username, Password = password, Role = role };
			InMemoryDb.Users.Add(newUser);

			// Auto-login after registration for demo
			HttpContext.Session.SetString("User", JsonConvert.SerializeObject(newUser));
			return RedirectToAction("Dashboard", "Home");
		}
	}
}