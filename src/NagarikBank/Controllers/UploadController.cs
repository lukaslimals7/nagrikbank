using System;
using System.IO;
using System.Threading.Tasks;
using NagarikBank.Helpers.Authorization.Attributes;
using Microsoft.AspNetCore.Mvc;
using NagarikBank.Interfaces;

namespace NagarikBank.Controllers
{
    [Route("[controller]/[action]")]
    [AuthorizeNormal(AuthorizeAttributeTypes.Mvc)]
    public class UploadController : MvcBaseContoller
    {
        private readonly IUploadFileBL _uploadFileBL;

        public UploadController(IUploadFileBL uploadFileBL)
        {
            _uploadFileBL = uploadFileBL;
        }

        public async Task<IActionResult> UploadTransactions()
        {
            ViewBag.Success = false;

            try
            {
                if (Request.Form.Files.Count != 1)
                {
                    return View();
                }
            }
            catch (Exception)
            {
                return View();
            }
            
            var file = Request.Form.Files[0];

            using MemoryStream memoryStream = new MemoryStream();            
            await file.CopyToAsync(memoryStream);

            string parsedXml = _uploadFileBL.UploadFile(file.FileName, memoryStream);
            if (string.IsNullOrEmpty(parsedXml))
            {
                return View();
            }

            ViewBag.Success = true;
            ViewBag.Content = parsedXml;

            return View();
        }
    }
}
