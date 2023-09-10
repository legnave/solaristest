using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.BLL
{
    public class ProgressionTargetsBLL : IProgressionTargetsBLL
    {
        public List<ProgressionTargetsGet_Result> Get(Guid localAuthorityCareID, bool IsForChart = true)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.ProgressionTargetsGet(localAuthorityCareID, IsForChart).ToList();
                return data;
            }
        }

        public List<ProgressionTargetsTypesGet_Result> ProgressionTargetTypesGet(int? localAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var data = context.ProgressionTargetsTypesGet(localAuthorityCareID).ToList();
                return data;
            }
        }

        public int Insert(ProgressionTargetsGet_Result model)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var result = context.ProgressionTargetsAddUpdate(model.ID, model.LocalAuthorityCareID, model.TypeID, model.ScoreAtPlacement, model.ThreeMonthTarget, model.SixMonthTarget, model.TwelveMonthTarget);
                return result;
            }
        }

        public int Delete(Guid LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.ProgressionTargetsDelete(LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    return Convert.ToInt32(objParam.Value);
                }
                return 0;
            }
        }
    }
}
