using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace NagarikBank.Interfaces
{
    public interface IUploadFileBL
    {
        string UploadFile(string filename, MemoryStream stream);
    }
}
