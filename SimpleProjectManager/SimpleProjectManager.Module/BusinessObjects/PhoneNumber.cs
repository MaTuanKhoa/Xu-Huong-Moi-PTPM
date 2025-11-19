using System.ComponentModel;
using DevExpress.Persistent.BaseImpl.EF;

namespace SimpleProjectManager.Module.BusinessObjects
{
    [DefaultProperty(nameof(Number))]
    public class PhoneNumber : BaseObject
    {
        public virtual String Number { get; set; }
        public virtual String PhoneType { get; set; }
        public override String ToString()
        {
            return Number;
        }
    }
}
