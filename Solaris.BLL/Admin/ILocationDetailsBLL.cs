using Solaris.DAL;
using System.Collections.Generic;

namespace Solaris.BLL.Admin
{
    public interface ILocationDetailsBLL
    {
        int Add(LocationDetailsGet_Result data);
        List<LocationDetailsGet_Result> Get(int? ID);
    }
}