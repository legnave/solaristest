using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
    public class KeyworkActivtiyPlannerAddModel
    {
        public Guid LocalAuthorityCareID { get; set; }
        public string type { get; set; }
        public bool AllowDelete { get; set; } = false;
        public LocalAuthorityCareListGet_Result localAuthorityDetails { get; set; }

        public KeyworkActivityPlannerGet_Result KeyworkActivityPlanDetails { get; set; }
        public KeyworkActivityPlannerSessionReviewGet_Result KeyworkActivityPlanReviewDetails { get; set; }

        public List<KeyworkActivityInKeyworkActivityPlannerGet_Result> lstKeyworkActivityPlanActivity1 { get; set; }
        public List<KeyworkActivityInKeyworkActivityPlannerGet_Result> lstKeyworkActivityPlanActivity2 { get; set; }
        public List<KeyworkActivityCountByLocalAuthorityCare_Result> lstSelectedDiscussionCount { get; set; }
        public List<KeyworkActivityCountByLocalAuthorityCare_Result> lstSelectedActivitiesCount { get; set; }
        public List<KeyworkActivityDiscussionInKeyworkActivityPlannerGet_Result> lstKeyworkActivityPlanActivityDiscussion1 { get; set; }
        public List<KeyworkActivityDiscussionInKeyworkActivityPlannerGet_Result> lstKeyworkActivityPlanActivityDiscussion2 { get; set; }
    }
}
