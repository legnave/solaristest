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
    public class StaffDetailsBLLMock : IStaffDetailsBLL
    {
        public Mock<IStaffDetailsBLL> MockStaffDetailsBLL { get; } = new Mock<IStaffDetailsBLL>();
        public StaffDetailsBLLMock()
        {
            MockStaffDetailsBLL.Setup(x => x.AddUpdate(It.IsAny<StaffDetailsGet_Result>(), It.IsAny<Guid>()))
                                 .Returns(1);

            MockStaffDetailsBLL.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<Guid>()))
                                 .Returns(1);

            MockStaffDetailsBLL.Setup(x => x.Get(It.IsAny<Guid>(), It.IsAny<int?>(), It.IsAny<Guid>()))
                                .Returns(new List<StaffDetailsGet_Result>());

        }

        public int AddUpdate(StaffDetailsGet_Result data, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID)
        {
            return 1;
        }

        public List<StaffDetailsGet_Result> Get(Guid UserID, int? ID, Guid? NewID = null)
        {
            return new List<StaffDetailsGet_Result>();
        }
    }
}
