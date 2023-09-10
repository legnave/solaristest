using Moq;
using Solaris.BLL.Admin;
using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.UnitTests.Solaris.BLL.Admin.Mock
{
    public class UnitDetailsBLLMock : IUnitDetailsBLL
    {
        public Mock<IUnitDetailsBLL> MockUnitDetailsBLL { get; } = new Mock<IUnitDetailsBLL>();
        public int AddImages(int UnitID, List<UnitDetailsImagesGet_Result> data)
        {
           return 1;
        }

        public int AddUpdate(UnitDetailsGet_Result data, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID)
        {
            return 1;
        }

        public List<UnitDetailsGet_Result> Get(Guid UserID, int? ID = null, Guid? NewID = null, bool IsShowActivity = false)
        {
            return new List<UnitDetailsGet_Result>();
        }

        public List<UnitDetailsImagesGet_Result> ImageDetailsGet(int UnitID)
        {
            return new List<UnitDetailsImagesGet_Result>();
        }
    }
}
