using Microsoft.AspNetCore.Mvc;
using NagarikBank.Helpers.Authorization.Attributes;
using NagarikBank.Helpers;
using NagarikBank.Ctf.Models;
using Microsoft.Extensions.Options;
using System.Linq;
using NagarikBank.Interfaces;
using System.Threading.Tasks;

namespace NagarikBank.Controllers
{
    [Authenticate]
    public class HomeController : MvcBaseContoller
    {
        public HomeController()
        {
        }

        public IActionResult Index()
        {

            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
