using Moq;
using Solaris.BLL.Admin;
using Solaris.DAL;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.Admin
{
    public class LocationDetailsBLLMock : ILocationDetailsBLL
    {
        public Mock<ILocationDetailsBLL> MockLocationDetailBLL { get; } = new Mock<ILocationDetailsBLL>();
        public LocationDetailsBLLMock()
        {
            MockLocationDetailBLL.Setup(x => x.Add(It.IsAny<LocationDetailsGet_Result>()))
                                  .Returns(1);

            MockLocationDetailBLL.Setup(x => x.Get(It.IsAny<int?>()))
                                  .Returns(new List<LocationDetailsGet_Result>());
        }
        public int Add(LocationDetailsGet_Result data)
        {
            return 1;
        }

        public List<LocationDetailsGet_Result> Get(int? ID)
        {
            return new List<LocationDetailsGet_Result>();
        }
    }
}
