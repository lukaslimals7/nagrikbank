using Microsoft.AspNetCore.Mvc;
using NagarikBank.Helpers.Authorization.Attributes;
using NagarikBank.Helpers;
using NagarikBank.Interfaces;
using System.Threading.Tasks;

namespace NagarikBank.Controllers
{
    [AuthorizeNormal(AuthorizeAttributeTypes.Mvc)]
    public class ProfileController : MvcBaseContoller
    {
        public ProfileController()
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
