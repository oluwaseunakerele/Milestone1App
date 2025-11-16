using ButtonGrid.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace ButtonGrid.Controllers
{
    public class ButtonController : Controller
    {
        private static readonly List<ButtonModel> buttons = [];
        readonly string[] buttonImages = ["magicButton1.png", "magicButton2.png", "magicButton3.png", "magicButton4.png"];

        public ButtonController()
        {
            if (buttons.Count == 0)
            {
                for (int i = 0; i < 25; i++)
                {
                    int number = RandomNumberGenerator.GetInt32(0, 4);
                    buttons.Add(new(i, number, buttonImages[number]));
                }
            }
        }

        public IActionResult Index()
        {
            return View(buttons);
        }

        public IActionResult ButtonClick(int id)
        {
            ButtonModel btn = buttons.FirstOrDefault(b => b.Id == id);
            if (btn != null)
            {
                btn.ButtonState = (btn.ButtonState + 1) % 4;
                btn.ButtonImage = buttonImages[btn.ButtonState];
            }

            bool isAllSame = true;
            foreach (ButtonModel b in buttons)
            {
                if (!(b.ButtonState == buttons[0].ButtonState))
                {
                    isAllSame = false;
                }
            }

            if (isAllSame)
            {
                TempData["Message"] = "Congratulations on matching all the buttons!";
            } 

            return RedirectToAction("Index");
        }

        public IActionResult PartialPageUpdate(int id)
        {
            ButtonModel btn = buttons.FirstOrDefault(b => b.Id == id);
            if (btn != null)
            {
                btn.ButtonState = (btn.ButtonState + 1) % 4;
                btn.ButtonImage = buttonImages[btn.ButtonState];
            }
            return PartialView("_Button", btn);
        }

        public IActionResult RightClickPartialPageUpdate(int id)
        {
            ButtonModel btn = buttons.FirstOrDefault(b => b.Id == id);
            if (btn != null)
            {
                btn.ButtonState = (btn.ButtonState + 3) % 4;
                btn.ButtonImage = buttonImages[btn.ButtonState];
            }
            return PartialView("_Button", btn);
        }
    }
}
