using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
using System.Data.Entity.Core.Objects;
using Solaris.BLL.Admin;

namespace Solaris.BLL.TeamDashboard
{
    public class PEPReportDetailsBLL : IPEPReportDetailsBLL
    {
        public List<PEPReportDetailsGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID, Guid? NewID = null)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.PEPReport), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return context.PEPReportDetailsGet(ID, NewID, LocalAuthorityCareID).ToList();
            }
        }

        public int AddUpdate(PEPReportDetailsGet_Result data, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.PEPReportDetailsAddUpdate(data.ID, data.LocalAuthorityCareID, data.NameOfDocument, data.DateOfCreation, data.CreatedBy, data.OtherDetails, data.FileName, data.OriginalFileName, data.DateOfPlan, data.IsPublish, data.ReportDueDate, UserID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.PEPReport), (data.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(result), Convert.ToString(data.NameOfDocument), LocalAuthorityCareID: data.LocalAuthorityCareID);
                return result;
            }
        }

        public int ImageInsert(PEPReportImagesGET_Result data)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.PEPReportImagesInsert(data.PepReportID, data.OriginalFileName, data.FileName, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    return Convert.ToInt32(objParam.Value);
                }
                return 0;
            }
        }


        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.PEPReportDetailsDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.PEPReport), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }
    }
}
