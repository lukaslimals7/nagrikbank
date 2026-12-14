using NagarikBank.Models.PortalSearch;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NagarikBank.Interfaces
{
    public interface IPortalSearchBL
    {
        PortalSearchModel Search(string search);
    }
}
