using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;

namespace SimpleProjectManager.Module.BusinessObjects
{
    [DefaultProperty(nameof(Text))]
    [ImageName("BO_Note")]
    public class Note
    {

        [Key, Browsable(false)]
        [DevExpress.ExpressApp.Data.Key]
        [HideInUI(HideInUI.All)]
        public virtual Guid ID { get; set; }
        public virtual String Author { get; set; }
        public virtual DateTime? DateTime { get; set; }

        [FieldSize(FieldSizeAttribute.Unlimited)]
        public virtual String Text { get; set; }
    }
}
