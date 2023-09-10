using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solaris.DAL;
namespace Solaris.Modal.Models
{
    public class BehaviourStatisticsViewModel
    {
        public Guid LocalAuthorityCareID { get; set; }
        public string viewType { get; set; }
        public BehaviourStatisticsGet_Result behaviourStatisticsDetails { get; set; } = new BehaviourStatisticsGet_Result();
        public List<BehaviourStatisticsGet_Result> lstBehaviourStatisticsDetails { get; set; } = new List<BehaviourStatisticsGet_Result>();

    }
}
