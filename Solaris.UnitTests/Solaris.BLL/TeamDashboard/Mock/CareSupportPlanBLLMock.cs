using System;
using Solaris.DAL;
using Solaris.Modal.Models;
using Solaris.BLL.TeamDashboard;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.TeamDashboard.Mock
{
    internal class CareSupportPlanBLLMock : ICareSupportPlanBLL
    {
        public int AddtionalInformationAdd(CareSupportPlanAddModel model)
        {
            return 1;
        }

        public int AddUpdate(CareSupportPlanAddModel model, Guid UserID)
        {
            return 1;
        }

        public int Delete(int ID, int LocalAuthorityCareID, Guid UserID, Guid? LCId)
        {
            return 1;
        }

        public List<CareSupportPlanGet_Result> Get(Guid UserID, int? ID, Guid? LocalAuthorityCareID)
        {
            return new List<CareSupportPlanGet_Result>();
        }

        public List<CareSupportPlanEducationEntrollmentGet_Result> GetEducationEntrollemntDetails(Guid UserID, int? CareSupportPlanID)
        {
            return new List<CareSupportPlanEducationEntrollmentGet_Result>();
        }

        public List<CareSupportPlanHealthRegistrationGet_Result> GetHealthRegistrationDetails(Guid UserID, int? CareSupportPlanID)
        {
            return new List<CareSupportPlanHealthRegistrationGet_Result>();
        }

        public List<CareSupportPlanTargetDetailsGet_Result> GetTargetDetails(Guid UserID, int? CareSupportPlanID, Guid? LocalAuthorityCareID)
        {
            return new List<CareSupportPlanTargetDetailsGet_Result>();
        }
    }
}
