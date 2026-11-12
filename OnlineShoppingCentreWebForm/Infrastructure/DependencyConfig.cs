using Autofac;
using OnlineShoppingCentreWebForm.Data;
using OnlineShoppingCentreWebForm.Helpers;
using OnlineShoppingCentreWebForm.Repositories;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using OnlineShoppingCentreWebForm.Models;

namespace OnlineShoppingCentreWebForm.Infrastructure
{
    public class DependencyConfig
    {
        public static IContainer RegisterDependencies()
        {
            var builder = new ContainerBuilder();

            // --------------------------------
            // Database
            // --------------------------------

            builder.RegisterType<ApplicationDbContext>()
                .AsSelf()
                .InstancePerRequest();

            builder.Register(c =>
                {
                    var context = c.Resolve<ApplicationDbContext>();

                    return new ApplicationUserManager(
                        new UserStore<ApplicationUser>(context));
                })
            .AsSelf()
            .InstancePerRequest();

            // --------------------------------
            // Repositories
            // --------------------------------
            builder.RegisterGeneric(typeof(Repository<>))
                .As(typeof(IRepository<>))
                .InstancePerRequest();

            builder.RegisterType<OrderRepository>()
                .As<IOrderRepository>()
                .InstancePerRequest();

            builder.RegisterType<CartRepository>()
                .As<ICartRepository>()
                .InstancePerRequest();

            builder.RegisterType<UnitOfWork>()
                .As<IUnitOfWork>()
                .InstancePerRequest();

            builder.RegisterType<FileRepository>()
                .As<IFileRepository>()
                .InstancePerRequest();


            // Add other repositories here as you create them.

            // --------------------------------
            // Services
            // --------------------------------

            builder.Register(c => new BrevoSettings
            {
                ApiKey = System.Configuration.ConfigurationManager
                .AppSettings["BrevoApiKey"],

                        SenderEmail = System.Configuration.ConfigurationManager
                .AppSettings["BrevoSenderEmail"],

                        SenderName = System.Configuration.ConfigurationManager
                .AppSettings["BrevoSenderName"]
            })
            .AsSelf()
            .SingleInstance();

            builder.RegisterType<AppEmailService>()
            .AsSelf()
            .InstancePerRequest();

            return builder.Build();
        }
    }
}