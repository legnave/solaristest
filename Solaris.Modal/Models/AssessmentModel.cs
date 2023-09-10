using Solaris.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solaris.Modal.Models
{
    public class AssessmentModel
    {
        public List<QuestionCategoryGet_Result> LstQuestionCategory { get; set; }
        public List<QuestionTypeGet_Result> LstQuestionType { get; set; }
        public List<AnswerRequiredGet_Result> LstAnswerRequired { get; set; }
        public List<AnswerGet_Result> LstAnswer { get; set; }
        public List<SubAnswerGet_Result> LstSubAnswer { get; set; }

        public List<AssessmentUserGet_Result> lstAU { get; set; }
        public AnswerModel AnsModel { get; set; }
        public AssessmentUser AssmetUser { get; set; }
        public string FullName { get; set; }
        public Guid LocalAuthorityCareID { get; set; }
        public bool IsPublish { get; set; } = false;
    }

    public class AnswerModel
    {
        public List<UserAnswer> LstUserAnswer = new List<UserAnswer>();
    }
}
