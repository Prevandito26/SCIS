using App.Data.Domain;
using App.Data;
using App.Service.InvoiceWarehouse;
using System.Web.Http;
using Unity;
using Unity.Lifetime;
using Unity.WebApi;

namespace PIS.WebAPI
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
			var container = new UnityContainer();
            // register all your components with the container here
            // it is NOT necessary to register your controllers            
            // e.g. container.RegisterType<ITestService, TestService>();
            // Registrasi semua dependency
            container.RegisterType<IDocumentHelper, DocumentHelper>(new HierarchicalLifetimeManager());
            container.RegisterType<InvoiceWarehouseContext>(new HierarchicalLifetimeManager());
            container.RegisterType<EmployeeMasterContext>(new HierarchicalLifetimeManager());
            container.RegisterType<EfDbContext>(new HierarchicalLifetimeManager());
            container.RegisterType<IBatchHelper, BatchHelper>(new HierarchicalLifetimeManager());


            GlobalConfiguration.Configuration.DependencyResolver = new UnityDependencyResolver(container);
        }
    }
}