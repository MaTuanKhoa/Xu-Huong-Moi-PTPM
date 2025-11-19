using System.Collections.ObjectModel;
using DevExpress.ExpressApp;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;

namespace SimpleProjectManager.Module.BusinessObjects;

[DefaultClassOptions]
[NavigationItem("Sales")]
public class Product : BaseObject, IXafEntityObject
{
    public virtual string Name { get; set; }
    public virtual decimal UnitPrice { get; set; }

    void IXafEntityObject.OnCreated() { }
    void IXafEntityObject.OnLoaded() { }
    void IXafEntityObject.OnSaving() { }
}
