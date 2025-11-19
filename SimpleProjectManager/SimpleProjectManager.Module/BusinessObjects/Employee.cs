using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Filtering;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;

namespace SimpleProjectManager.Module.BusinessObjects
{
    [NavigationItem("Human Manager")]
    [DefaultClassOptions]
    [ObjectCaptionFormat("{0:FullName}")]
    [DefaultProperty(nameof(FullName))]
    public class Employee : BaseObject
    {
        public virtual String FirstName { get; set; }
        public virtual String MiddleName { get; set; }
        public virtual String LastName { get; set; }
        public virtual DateTime? Birthday { get; set; }
        public virtual Department Department { get; set; }
        public virtual Position Position { get; set; }
        public virtual Address Address { get; set; }

        [Browsable(false)]
        public virtual int TitleOfCourtesy_Int { get; set; }

        [NotMapped]
        public virtual TitleOfCourtesy TitleOfCourtesy { get; set; }

        [SearchMemberOptions(SearchMemberMode.Exclude)]
        public String FullName
        {
            get { return ObjectFormatter.Format(FullNameFormat, this, EmptyEntriesMode.RemoveDelimiterWhenEntryIsEmpty); }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public String DisplayName
        {
            get { return FullName; }
        }
        public static String FullNameFormat = "{FirstName} {MiddleName} {LastName}";

        [FieldSize(255)]
        public virtual String Email { get; set; }

        [RuleRegularExpression(@"(((http|https)\://)[a-zA-Z0-9\-\.]+\.[a-zA-Z]{2,3}(:[a-zA-Z0-9]*)?/?([a-zA-Z0-9\-\._\?\,\'/\\\+&amp;amp;%\$#\=~])*)|([a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,6})", CustomMessageTemplate = @"Invalid ""Web Page Address"".")]
        public virtual string WebPageAddress { get; set; }

        [StringLength(4096)]
        public virtual string Notes { get; set; }
        public virtual IList<DemoTask> DemoTasks { get; set; } = new ObservableCollection<DemoTask>();

        [DataSourceProperty("Department.Employees", DataSourcePropertyIsNullMode.SelectAll), DataSourceCriteria("Position.Title = 'Manager'")]
        public virtual Employee Manager { get; set; }
    }
    public enum TitleOfCourtesy
    {
        Dr,
        Miss,
        Mr,
        Mrs,
        Ms
    }
}
