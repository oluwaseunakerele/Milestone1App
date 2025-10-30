using LoginRegistrationApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LoginRegistrationApp.Filters
{
    public class AdminCheckFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string userInfo = context.HttpContext.Session.GetString("User");
            if (userInfo == null)
            {
                context.Result = new RedirectResult("/User/Index");
                return;
            }

            try
            {
                UserModel user = ServiceStack.Text.JsonSerializer.DeserializeFromString<UserModel>(userInfo);
                if (user.Groups.Contains("Admin") == false)
                {
                    context.Result = new RedirectResult("/User/Index");
                    return;
                }
            }
            catch
            {
                context.Result = new RedirectResult("/User/Index");
                return;
            }
        }
    }
}
