using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;

namespace SimpleProjectManager.Module.BusinessObjects
{
    public enum OrderStatus { InOrdering = 0, BePaid = 1, Completed = 2 }

    [DefaultClassOptions]
    [NavigationItem("Sales")]
    [DisplayColumn("DisplayName")]
    [Appearance("OrderPaidGreen", Criteria = "NeedPay == 0", BackColor = "PaleGreen", TargetItems = "*")]
    public class Order : BaseObject, IXafEntityObject
    {
        public virtual Customer Customer { get; set; }
        // Chọn Product trước; ImmediatePostData giúp reload Accessory lookup ngay khi đổi Product
        [ImmediatePostData]
        public virtual Product Product { get; set; }
        public virtual Project Project { get; set; }
        public virtual IList<ProjectTask> Tasks { get; set; } = new ObservableCollection<ProjectTask>();
        public virtual int OrderNumber { get; set; }
        public string DisplayName => $"Order #{OrderNumber}";

        // Lọc: IsGlobal = true OR Product = @This.Product
        // => XAF tự dịch tiêu chí này cho EF, không lo Guid/int
        [DataSourceCriteria("IsGlobal Or Product = @This.Product")]
        public virtual int ProductQuantity { get; set; } = 1;

        public virtual decimal UnitPrice { get; set; }      // snapshot từ Product.UnitPrice
        public virtual decimal Discount { get; set; }
        public virtual decimal Total => UnitPrice * ProductQuantity - Discount;
        [NotMapped]                       // Không lưu cột NeedPay nữa, chỉ tính theo Payments
        public decimal NeedPay
        {
            get
            {
                decimal paid = 0m;

                // Payments là ObservableCollection<Payment>, EF/XAF sẽ tự loại bản ghi đã delete (soft delete)
                foreach (var p in Payments ?? Enumerable.Empty<Payment>())
                    paid += p?.Amount ?? 0m;

                var np = Total - paid;
                return np < 0m ? 0m : np;
            }
        }
        [ReadOnly(true)]
        public virtual OrderStatus Status { get; protected set; } = OrderStatus.InOrdering;

        public virtual IList<Payment> Payments { get; set; } = new ObservableCollection<Payment>();


        // ===== XAF lifecycle =====
        void IXafEntityObject.OnCreated() { }
        void IXafEntityObject.OnLoaded() { }
        void IXafEntityObject.OnSaving()
        {
            // Tự lấy giá từ Product
            UnitPrice = Product?.UnitPrice ?? 0m;
            if (ProductQuantity < 1)
                ProductQuantity = 1;

            // Tự tăng OrderNumber
            if (OrderNumber == 0)
            {
                var max = ObjectSpace.GetObjects<Order>().Max(x => (int?)x.OrderNumber) ?? 0;
                OrderNumber = max + 1;
            }

            // Set trạng thái theo NeedPay đã tính sẵn
            if (NeedPay <= 0m)
                Status = OrderStatus.BePaid;
            else if (Status == OrderStatus.BePaid || Status == OrderStatus.Completed)
                Status = OrderStatus.InOrdering;
        }
    }
}
