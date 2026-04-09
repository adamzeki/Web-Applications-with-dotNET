using Humanizer.Localisation.TimeToClockNotation;
using Microsoft.AspNetCore.Mvc;

namespace List_8_vs.Controllers
{
    public class GameController : Controller
    {
        public int range
        {
            get 
            { 
                return HttpContext.Session.GetInt32("range") == null ? 10 : (int)HttpContext.Session.GetInt32("range"); 
            }
            private set
            {
                HttpContext.Session.SetInt32("range", value);
            }
        }
        public int number
        {
            get
            {
                return HttpContext.Session.GetInt32("number") == null ? -1 : (int)HttpContext.Session.GetInt32("number");
            }
            private set
            {
                HttpContext.Session.SetInt32("number", value);
            }
        }
       public int attempt
        {
            get
            {
                return HttpContext.Session.GetInt32("attempt") == null ? -1 : (int)HttpContext.Session.GetInt32("attempt");
            }
            private set
            {
                HttpContext.Session.SetInt32("attempt", value);
            }
        }

        public IActionResult Index()
        {
            return View();
        }

        [Route("Set,{n}")]
        public IActionResult Set(int n)
        {
            range = n;
            ViewData["Header"] = "Setting the range";
            ViewData["Range"] = range;
            return View();
        }

        [Route("Draw")]
        public IActionResult Draw()
        {
            attempt = 0;
            Random rng = new Random();
            number = rng.Next(range);
            ViewData["Header"] = "The number was drawn";
            return View();
        }

        [Route("Guess,{n}")]
        public IActionResult Guess(int n)
        {
            if(n == number)
            {
                ViewData["Header"] = "Correct!";
                ViewData["Content"] = $"The number was {n}! It took you {attempt} attempts";
                ViewData["CssStyle"] = "correct";
            }
            else
            {
                attempt++;
                ViewData["Content"] = $"This was the {attempt} attempt";

                if(n < number)
                {
                    ViewData["Header"] = "Too small!";
                    ViewData["CssStyle"] = "too-small";
                }
                else
                {
                    ViewData["Header"] = "Too big!";
                    ViewData["CssStyle"] = "too-big";
                }
            }
            return View();
        }
    }
}
