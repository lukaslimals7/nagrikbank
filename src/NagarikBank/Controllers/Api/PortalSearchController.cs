using NagarikBank.Helpers.Authorization.Attributes;
using Microsoft.AspNetCore.Mvc;
using NagarikBank.Interfaces;
using NagarikBank.Models.PortalSearch;

namespace NagarikBank.Controllers.Api
{
    [AuthorizeNormal(AuthorizeAttributeTypes.Api)]
    public class PortalSearchController : ApiBaseController
    {
        private readonly IPortalSearchBL _portalSearchBL;

        public PortalSearchController(IPortalSearchBL portalSearchBL)
        {
            _portalSearchBL = portalSearchBL;
        }

        [HttpGet]
        public IActionResult Index(string searchString)
        {
            PortalSearchModel portalSearchModel = _portalSearchBL.Search(searchString);

            return Ok(portalSearchModel);
        }
    }
}