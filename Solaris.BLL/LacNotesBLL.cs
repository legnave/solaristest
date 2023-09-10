using Solaris.BLL.Admin;
using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.BLL
{
    public class LacNotesBLL : ILacNotesBLL
    {
        public List<LacNotesGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.LacNotes), Convert.ToInt32(Activities.View), UserID, Convert.ToString(ID), Convert.ToString(ID), LocalAuthorityCareID: LocalAuthorityCareID);
                return context.LacNotesGet(ID, LocalAuthorityCareID).ToList();
            }
        }

        public int AddUpdate(LacNotesGet_Result model, Guid UserID)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                context.LacNotesAddUpdate(model.ID, model.LocalCareAuthorityID, model.ReportDate, model.StaffInvolved, model.CareProfessionalInvolved, model.DetailsOfLacReview, model.ReportDueDate, model.IsPublish, UserID, objParam);
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.LacNotes), (model.ID > 0 ? Convert.ToInt32(Activities.Edit) : Convert.ToInt32(Activities.Add)), UserID, Convert.ToString(Convert.ToInt32(objParam.Value)), Convert.ToString(model.ReportDate), LocalAuthorityCareID: model.LocalCareAuthorityID);
                return Convert.ToInt32(objParam.Value);
            }
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            using (SolarisDataContext context = new SolarisDataContext())
            {
                var objParam = new ObjectParameter("ReturnValue", System.Data.SqlDbType.Int);
                var result = context.LACNotesDelete(ID, LocalAuthorityCareID, objParam);
                if (objParam != null && !string.IsNullOrEmpty(Convert.ToString(objParam.Value)))
                {
                    result = Convert.ToInt32(objParam.Value);
                }
                new ActivityLogBLL().Add(Convert.ToInt32(ModuleDetails.LacNotes), Convert.ToInt32(Activities.Delete), UserID, Convert.ToString(ID), "", LocalAuthorityCareID: LCId);
                return result;
            }
        }
    }
}
