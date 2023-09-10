using Solaris.BLL;
using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.UnitTests.Solaris.BLL.Others.Mock
{
    internal class LocalAuthorityCareListBLLMock : ILocalAuthorityCareListBLL
    {
        public List<ActiveChildDetailsGet_Result> ActiveChildDetails()
        {
            return new List<ActiveChildDetailsGet_Result>();
        }

        public int Delete(int ID, Guid UserID)
        {
            return 1;
        }

        public int DeleteGallaryImage(int ImageID)
        {
            return 1;
        }

        public int EndPlacement(Guid ID, Guid UserID, bool IsPlacement)
        {
            return 1;
        }

        public int ExternalDocumentDelete(int ID, int ModuleID, Guid UserID)
        {
            return 1;
        }

        public List<LocalAuthorityCareDocumentDetailsGet_Result> ExternalDocumentGet(int? ID, int? LocalAuthorityCareID, int? TypeID)
        {
            return new List<LocalAuthorityCareDocumentDetailsGet_Result>();
        }

        public List<LocalAuthorityCareListGet_Result> Get(int? ID, int? localAuthorityID, bool? IsActive, Guid? NewID = null)
        {
            return new List<LocalAuthorityCareListGet_Result>();
        }

        public int Insert(LocalAuthorityCareListViewModel model, Guid UserID)
        {
            return 1;
        }

        public List<LocalAuthorityCareDocumentDetailsGetWithCount_Result> LocalAuthorityCareDocumentDetailsGet(int? localAuthorityID)
        {
            return new List<LocalAuthorityCareDocumentDetailsGetWithCount_Result>();
        }

        public void LocalAuthorityCareDocumentInsert(LocalAuthorityCareDocumentDetailsGet_Result data, Guid UserID, int ModuleID)
        {
            throw new NotImplementedException();
        }

        public List<LocalAuthorityCareImagesGet_Result> LocalAuthorityCareImagesGet(int? ID, int? LocalAuthorityCareID, int month, int year)
        {
            return new List<LocalAuthorityCareImagesGet_Result>();
        }

        public int LocalAuthorityCareImagesInsert(LocalAuthorityCareImagesGet_Result data)
        {
            return 1;
        }

        public List<localAuthorityCareListReportCountGet_Result> LocalAuthorityCareListReportCountGet(Guid? localAuthorityID)
        {
            return new List<localAuthorityCareListReportCountGet_Result>();
        }

        public int Update(LocalAuthorityCareListViewModel model, Guid UserID)
        {
            return 1;
        }

        public int UpdatePrimaryOutcomes(Guid ID, string UpdatedType, int UpdatedValue)
        {
            return 1;
        }

        public LocalAuthorityCareListViewModel View(Guid? localAuthorityCareID, int? ID = null)
        {
            return new LocalAuthorityCareListViewModel();
        }

        public LocalAuthorityCareListViewModel ViewDetails(Guid? localAuthorityCareID, int? ID = null)
        {
            return new LocalAuthorityCareListViewModel();
        }
    }
}
