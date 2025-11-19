using System.Collections.ObjectModel;
using System.ComponentModel;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;

namespace SimpleProjectManager.Module.BusinessObjects
{
    [NavigationItem("Planning")]
    // Use this attribute to specify the property whose value is displayed in Detail View captions, the leftmost column of a List View, and in Lookup List Views.
    [DefaultProperty(nameof(Name))]
    public class Project : BaseObject
    {
        public virtual string Name { get; set; }
        public virtual Customer Customer { get; set; }
        // Nếu coi Project là một “gói dịch vụ”
        public virtual Product Product { get; set; }
        // Tasks của Project
        public virtual IList<ProjectTask> Tasks { get; set; } = new ObservableCollection<ProjectTask>();
        // Nếu 1 Project có thể có nhiều Order:
        public virtual IList<Order> Orders { get; set; } = new ObservableCollection<Order>();

    }
}
