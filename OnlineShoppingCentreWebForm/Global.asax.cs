using Autofac.Integration.Web;
using OnlineShoppingCentreWebForm.Data;
using OnlineShoppingCentreWebForm.Infrastructure;
using OnlineShoppingCentreWebForm.Migrations;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;

namespace OnlineShoppingCentreWebForm
{
    public class Global : HttpApplication, IContainerProviderAccessor
    {
        private static IContainerProvider _containerProvider;

        public IContainerProvider ContainerProvider
        {
            get { return _containerProvider; }
        }

        void Application_Start(object sender, EventArgs e)
        {
            Database.SetInitializer(
            new MigrateDatabaseToLatestVersion<
                ApplicationDbContext,
                Configuration>()
            );
            // Code that runs on application startup
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Configure Autofac.
            var container = DependencyConfig.RegisterDependencies();

            _containerProvider = new ContainerProvider(container);
        }
    }
}