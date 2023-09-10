using Solaris.DAL;
using System;
using System.Collections.Generic;

namespace Solaris.BLL.Admin
{
    public interface IUnitDetailsBLL
    {
        int AddImages(int UnitID, List<UnitDetailsImagesGet_Result> data);
        int AddUpdate(UnitDetailsGet_Result data, Guid UserID);
        int Delete(int ID, int LocalAuthorityCareID, Guid UserID);
        List<UnitDetailsGet_Result> Get(Guid UserID, int? ID = null, Guid? NewID = null, bool IsShowActivity = false);
        List<UnitDetailsImagesGet_Result> ImageDetailsGet(int UnitID);
    }
}