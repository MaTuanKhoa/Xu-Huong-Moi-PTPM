using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Updating;
using SimpleProjectManager.Module.BusinessObjects;

namespace SimpleProjectManager.Module.DatabaseUpdate;

// For more typical usage scenarios, be sure to check out https://docs.devexpress.com/eXpressAppFramework/DevExpress.ExpressApp.Updating.ModuleUpdater
public class Updater : ModuleUpdater
{
    public Updater(IObjectSpace objectSpace, Version currentDBVersion) :
        base(objectSpace, currentDBVersion)
    {
    }
    public override void UpdateDatabaseAfterUpdateSchema()
    {
        base.UpdateDatabaseAfterUpdateSchema();
        Employee employeeMary = ObjectSpace.FirstOrDefault<Employee>(x => x.FirstName == "Mary" && x.LastName == "Tellitson");
        if (employeeMary == null)
        {
            employeeMary = ObjectSpace.CreateObject<Employee>();
            employeeMary.FirstName = "Mary";
            employeeMary.LastName = "Tellitson";
            employeeMary.Email = "tellitson@example.com";
            employeeMary.Birthday = new DateTime(1980, 11, 27);
        }

        // 1. Product mẫu
        if (!ObjectSpace.GetObjectsQuery<Product>().Any())
        {
            var p1 = ObjectSpace.CreateObject<Product>();
            p1.Name = "Coca Cola";
            p1.UnitPrice = 1;

            var p2 = ObjectSpace.CreateObject<Product>();
            p2.Name = "Pepsi";
            p2.UnitPrice = 2;

            var p3 = ObjectSpace.CreateObject<Product>();
            p3.Name = "Snack";
            p3.UnitPrice = 0.5m;

            ObjectSpace.CommitChanges();
        }

        // 2. Customer mẫu
        Customer customer = ObjectSpace.FirstOrDefault<Customer>(c =>
            c.FirstName == "Ann" && c.LastName == "Devon");
        if (customer == null)
        {
            customer = ObjectSpace.CreateObject<Customer>();
            customer.FirstName = "Ann";
            customer.LastName = "Devon";
            customer.Company = "Eastern Connection";
            ObjectSpace.CommitChanges();
        }

        // 3. Order mẫu
        if (!ObjectSpace.GetObjectsQuery<Order>().Any())
        {
            var order = ObjectSpace.CreateObject<Order>();
            order.Customer = customer;
            order.Product = ObjectSpace.GetObjectsQuery<Product>().First();
            order.ProductQuantity = 3;
            order.Discount = 1;
            ObjectSpace.CommitChanges();
        }

        ObjectSpace.CommitChanges();

        ProjectTask task = ObjectSpace.FirstOrDefault<ProjectTask>(t =>
        t.Subject == "TODO: Conditional UI Customization");
        if (task == null)
        {
            task = ObjectSpace.CreateObject<ProjectTask>();
            task.Subject = "TODO: Conditional UI Customization";
            task.Status = ProjectTaskStatus.InProgress;
            task.AssignedTo = ObjectSpace.FirstOrDefault<Employee>(p =>
            p.FirstName == "John" && p.LastName == "Nilsen");
            task.StartDate = new DateTime(2023, 1, 27);
            task.Notes = "OVERVIEW: http://www.devexpress.com/Products/NET/Application_Framework/features_appearance.xml";
        }

        Project project = ObjectSpace.FirstOrDefault<Project>(p =>
        p.Name == "DevExpress XAF Features Overview");
        if (project == null)
        {
            project = ObjectSpace.CreateObject<Project>();
            project.Name = "DevExpress XAF Features Overview";
        }

        ObjectSpace.CommitChanges(); // Uncomment this line to persist created objects.
    }

    public override void UpdateDatabaseBeforeUpdateSchema()
    {
        base.UpdateDatabaseBeforeUpdateSchema();
    }
}
