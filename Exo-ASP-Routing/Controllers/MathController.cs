using Microsoft.AspNetCore.Mvc;

namespace Exo_ASP_Routing.Controllers
{
    public class MathController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public string Table(int table)
        {
            string result = $"Table de multiplication de {table}";
            for (int i = 1; i <= 10; i++)
            {
                result += $"\n{i} x {table} = {i * table}";
            }
            return result;
        }

        [Route("Math/{nb1}/plus/{nb2}")]
        [Route("Math/addition/{nb1}/{nb2}")]
        public string Addition(int nb1, int nb2)
        {
            return $"{nb1} + {nb2} = {nb1 + nb2}";
        }
    }
}
