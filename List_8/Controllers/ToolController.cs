using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.NET.StringTools;

namespace List_8_vs.Controllers
{
    public class ToolController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [Route("Tool/Solve/{a}/{b}/{c}")]
        public IActionResult Solution(double a, double b, double c)
        {
            ViewData["Equation"] = $"{a}x^2 + {b}x + {c} = 0";
            (int? solCount, double? x1, double? x2) sol = solveEquation(a, b, c);

            switch (sol.solCount)
            {
                case 0:
                    ViewData["Result"] = "No solutions";
                    ViewData["CssClass"] = "no-solutions";
                    break;
                case 1:
                    ViewData["Result"] = $"1 solution: x = {sol.x1}";
                    ViewData["CssClass"] = "one-solution";
                    break;
                case 2:
                    ViewData["Result"] = $"2 solutions: x1 = {sol.x1}, x2 = {sol.x2}";
                    ViewData["CssClass"] = "two-solutions";
                    break;
                case null:
                    ViewData["Result"] = "Infinite solutions";
                    ViewData["CssClass"] = "inf-solutions";
                    break;
            }

            return View();
        }

        private (int? solCount, double? x1, double? x2) solveEquation(double a, double b, double c)
        {
            if (a == 0)
            {
                if (b == 0)
                {
                    if (c == 0)
                    {
                        return (null, null, null);
                    }
                    return (0, null, null);
                }
                double x = -c / b;
                return (1, x, null);
            }
            double delta = b * b - 4 * a * c;

            if (delta < 0)
            {
                return (0, null, null);
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                return (1, x, null);
            }
            else
            {
                double sqrtDelta = Math.Sqrt(delta);
                double x1 = (-b - sqrtDelta) / (2 * a);
                double x2 = (-b + sqrtDelta) / (2 * a);
                return (2, x1, x2);
            }
        }
    }
}
