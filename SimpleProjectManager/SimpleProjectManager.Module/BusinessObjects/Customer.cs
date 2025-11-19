using System.Collections.ObjectModel;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using SimpleProjectManager.Module.BusinessObjects.SimpleProjectManager.Module.BusinessObjects;

namespace SimpleProjectManager.Module.BusinessObjects;
[NavigationItem("Marketing")]
public class Customer : BaseObject
{
    public virtual String FirstName { get; set; }
    public virtual String LastName { get; set; }
    [FieldSize(255)]
    public virtual String Email { get; set; }
    public virtual String Company { get; set; }
    public virtual String Occupation { get; set; }
    public virtual IList<Testimonial> Testimonials { get; set; } =
    new ObservableCollection<Testimonial>();
    public String FullName
    {
        get
        {
            return ObjectFormatter.Format("{FirstName} {LastName} ({Company})",
        this, EmptyEntriesMode.RemoveDelimiterWhenEntryIsEmpty);
        }
    }
    // Use this attribute to show or hide a column with the property's values in a List View.
    [HideInUI(HideInUI.ListView)]
    // Use this attribute to specify dimensions of an image property editor.
    [ImageEditor(ListViewImageEditorCustomHeight = 75, DetailViewImageEditorFixedHeight = 150)]
    public virtual MediaDataObject Photo { get; set; }
    public virtual IList<Order> Orders { get; set; } = new ObservableCollection<Order>();
    public virtual IList<Project> Projects { get; set; } = new ObservableCollection<Project>();
}
