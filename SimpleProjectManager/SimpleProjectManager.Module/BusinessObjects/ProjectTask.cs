using System.ComponentModel.DataAnnotations;
using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;

namespace SimpleProjectManager.Module.BusinessObjects
{
    [NavigationItem("Planning")]
    [RuleCriteria("EndDate >= StartDate",
    CustomMessageTemplate = "Start Date must be less than End Date")]
    [Appearance("Task_InProgress",
        TargetItems = "Subject;AssignedTo",
        Criteria = "Status = 1",
        BackColor = "LemonChiffon")]
    [Appearance("Task_Completed",
        TargetItems = "Subject;AssignedTo",
        Criteria = "Status = 2",
        BackColor = "PaleGreen")]
    [Appearance("Task_Deferred",
        TargetItems = "Subject;AssignedTo",
        Criteria = "Status = 3",
        BackColor = "LightGray")]
    public class ProjectTask : BaseObject
    {
        [FieldSize(255)]
        public virtual string Subject { get; set; }

        public virtual ProjectTaskStatus Status { get; set; }

        public virtual Employee AssignedTo { get; set; }

        public virtual DateTime? DueDate { get; set; }

        public virtual DateTime? StartDate { get; set; }

        public virtual DateTime? EndDate { get; set; }

        [StringLength(4096)]
        public virtual string Notes { get; set; }
        public virtual Project Project { get; set; }   // Dự án liên quan
        public virtual Order Order { get; set; }
        public virtual Customer Customer { get; set; }
    }

    public enum ProjectTaskStatus
    {
        NotStarted = 0,
        InProgress = 1,
        Completed = 2,
        Deferred = 3
    }
}
