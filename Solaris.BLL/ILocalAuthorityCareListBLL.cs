using Solaris.DAL;
using Solaris.Modal.Models;
using System;
using System.Collections.Generic;

namespace Solaris.BLL
{
    public interface ILocalAuthorityCareListBLL
    {
        List<ActiveChildDetailsGet_Result> ActiveChildDetails();
        int Delete(int ID, Guid UserID);
        int DeleteGallaryImage(int ImageID);
        int EndPlacement(Guid ID, Guid UserID, bool IsPlacement);
        int ExternalDocumentDelete(int ID, int ModuleID, Guid UserID);
        List<LocalAuthorityCareDocumentDetailsGet_Result> ExternalDocumentGet(int? ID, int? LocalAuthorityCareID, int? TypeID);
        List<LocalAuthorityCareListGet_Result> Get(int? ID, int? localAuthorityID, bool? IsActive, Guid? NewID = null);
        int Insert(LocalAuthorityCareListViewModel model, Guid UserID);
        List<LocalAuthorityCareDocumentDetailsGetWithCount_Result> LocalAuthorityCareDocumentDetailsGet(int? localAuthorityID);
        void LocalAuthorityCareDocumentInsert(LocalAuthorityCareDocumentDetailsGet_Result data, Guid UserID, int ModuleID);
        List<LocalAuthorityCareImagesGet_Result> LocalAuthorityCareImagesGet(int? ID, int? LocalAuthorityCareID, int month, int year);
        int LocalAuthorityCareImagesInsert(LocalAuthorityCareImagesGet_Result data);
        List<localAuthorityCareListReportCountGet_Result> LocalAuthorityCareListReportCountGet(Guid? localAuthorityID);
        int Update(LocalAuthorityCareListViewModel model, Guid UserID);
        int UpdatePrimaryOutcomes(Guid ID, string UpdatedType, int UpdatedValue);
        LocalAuthorityCareListViewModel View(Guid? localAuthorityCareID, int? ID = null);
        LocalAuthorityCareListViewModel ViewDetails(Guid? localAuthorityCareID, int? ID = null);
    }
}