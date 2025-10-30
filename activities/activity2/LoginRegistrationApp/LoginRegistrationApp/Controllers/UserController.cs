using LoginRegistrationApp.Filters;
using LoginRegistrationApp.Models;
using Microsoft.AspNetCore.Mvc;
using ServiceStack;

namespace LoginRegistrationApp.Controllers
{
    public class UserController : Controller
    {
        //static UserCollection users = new();
        //UsersDAO users = new();

        private IUserManager users;

        public UserController(IUserManager userManager)
        {
            users = userManager;
        }

        [AdminCheckFilter]
        public IActionResult AdminOnly()
        {
            return View();
        }

        [SessionCheckFilter]
        public IActionResult MembersOnly()
        {
            return View();
        }

        [SessionCheckFilter]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("User");
            return View("Index");
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ProcessLogin(LoginViewModel model)
        {

            string Username = model.Username;
            string Password = model.Password;

            UserModel userData = new(Username, Password);

            int id = users.CheckCredentials(Username, Password);

            if (id > 0)
            {
                userData = users.GetUserById(id);
                string userJson = ServiceStack.Text.JsonSerializer.SerializeToString(userData);
                HttpContext.Session.SetString("User", userJson);
                return View("LoginSuccess", userData);
            }
            else
            {
                return View("LoginFailure", userData);
            }
        }

        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        public IActionResult ProcessRegister(RegisterViewModel model)
        {
            UserModel newUser = new(model.Username, model.Password);
            newUser.Groups = "";
            foreach (var group in model.Groups)
            {
                if (group.IsSelected)
                {
                    newUser.Groups += group.GroupName + ",";
                }
            }

            newUser.Groups = newUser.Groups.TrimEnd(',');
            users.AddUser(newUser);

            return View("Index");
        }
    }
}
