using System.Collections.ObjectModel;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.Persistent.Base;
using SimpleProjectManager.Module.BusinessObjects;

namespace SimpleProjectManager.Module.Controllers
{
    // For more typical usage scenarios, be sure to check out https://docs.devexpress.com/eXpressAppFramework/DevExpress.ExpressApp.ViewController.
    public partial class OrderProjectController : ViewController
    {
        // Use CodeRush to create Controllers and Actions with a few keystrokes.
        // https://docs.devexpress.com/CodeRushForRoslyn/403133/
        public OrderProjectController()
        {
            InitializeComponent();
            TargetObjectType = typeof(Order);
            TargetViewType = ViewType.DetailView;     // ⭐ chỉ DetailView
            TargetViewNesting = Nesting.Root;        // (tuỳ chọn) chỉ root DetailView

            var action = new SimpleAction(this, "GenerateProject", PredefinedCategory.Edit)
            {
                Caption = "Generate Project"
            };
            action.Execute += GenerateProject_Execute;
        }

        private void GenerateProject_Execute(object sender, SimpleActionExecuteEventArgs e)
        {
            var order = View.CurrentObject as Order;
            if (order == null || order.Customer == null)
                return;

            var os = ObjectSpace;

            var project = os.CreateObject<Project>();
            project.Customer = order.Customer;
            project.Name = $"Project for {order.DisplayName}";

            if (project.Orders == null)
                project.Orders = new ObservableCollection<Order>();
            project.Orders.Add(order);

            order.Project = project;

            os.CommitChanges();

            // ⭐ ObjectSpace mới cho popup
            var newOs = Application.CreateObjectSpace(typeof(Project));
            var projectInNewOs = newOs.GetObject(project); // attach entity sang OS mới

            e.ShowViewParameters.CreatedView =
                Application.CreateDetailView(newOs, projectInNewOs);
            e.ShowViewParameters.TargetWindow = TargetWindow.NewModalWindow;
        }


        protected override void OnActivated()
        {
            base.OnActivated();
            // Perform various tasks depending on the target View.
        }
        protected override void OnViewControlsCreated()
        {
            base.OnViewControlsCreated();
            // Access and customize the target View control.
        }
        protected override void OnDeactivated()
        {
            // Unsubscribe from previously subscribed events and release other references and resources.
            base.OnDeactivated();
        }
    }
}
