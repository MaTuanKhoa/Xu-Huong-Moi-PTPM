using System.Collections.ObjectModel;
using System.ComponentModel;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;

namespace SimpleProjectManager.Module.BusinessObjects
{
    [DefaultClassOptions]
    [NavigationItem("Human Manager")]
    [DefaultProperty(nameof(Title))]
    public class Department : BaseObject
    {
        public virtual string Title { get; set; }
        public virtual string Office { get; set; }
        public virtual IList<Employee> Employees { get; set; } = new ObservableCollection<Employee>();
    }
}
