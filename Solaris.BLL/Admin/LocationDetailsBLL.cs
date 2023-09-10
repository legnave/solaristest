using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.BLL.Admin
{
    public class LocationDetailsBLL : ILocationDetailsBLL
    {
        public List<LocationDetailsGet_Result> Get(int? ID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                return context.LocationDetailsGet(ID).ToList();
            }
        }

        public int Add(LocationDetailsGet_Result data)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.UniqueIdentifier);
                var result = context.LocationDetailsInsertUpdate(data.ID, data.Name, data.Address, data.City, data.Pincode, data.PhoneNo, objParam);
                if (objParam.Value != DBNull.Value && objParam.Value != null && Convert.ToInt32(objParam.Value) != 0)
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                return result;
            }
        }
    }
}
