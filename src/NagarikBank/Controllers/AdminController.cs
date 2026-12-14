using Microsoft.AspNetCore.Mvc;
using NagarikBank.Helpers.Authorization.Attributes;
using NagarikBank.Interfaces;

namespace NagarikBank.Controllers
{
    [AuthorizeAdmin(AuthorizeAttributeTypes.Mvc)]
    public class AdminController : MvcBaseContoller
    {
        private readonly IAdminBL _adminBL;

        public AdminController(IAdminBL adminBL)
        {
            _adminBL = adminBL;
        }

        [HttpGet]
        public IActionResult Index()
        {
            string viewName = _adminBL.GetIndexViewName();

            return View(viewName);
        }
    }
}
