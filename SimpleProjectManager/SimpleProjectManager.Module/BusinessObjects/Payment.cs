using DevExpress.ExpressApp;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;

namespace SimpleProjectManager.Module.BusinessObjects;

[DefaultClassOptions]
[NavigationItem("Sales")]
public class Payment : BaseObject, IXafEntityObject
{
    public virtual Order Order { get; set; }
    public virtual decimal Amount { get; set; }

    void IXafEntityObject.OnCreated() { }
    void IXafEntityObject.OnLoaded() { }

    void IXafEntityObject.OnSaving() { }
}
