using Clean_arch.Application.Orders;
using Clean_arch.Application.Orders.Services;
using Clean_arch.Application.Products;
using Clean_arch.Contracts;
using Clean_arch.Domain.OrderAggregate.Services;
using Clean_arch.Domain.Orders.Repository;
using Clean_arch.Domain.Products.Repository;
using Clean_arch.Infrastructure;
using Clean_arch.Infrastructure.Persistent.Memory;
using Clean_arch.Infrastructure.Persistent.Memory.Orders;
using Clean_arch.Infrastructure.Persistent.Memory.Products;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Config
{
    public class ProjectBootstrapper
    {
        public static void Init(IServiceCollection services)
        {
            services.AddTransient<IOrderServives,OrderServices>();
            services.AddTransient<IOrderRepository,OrderRepository>();
            services.AddTransient<IProductServices,ProductServices>();
            services.AddTransient<IProductRepository,ProductRepository>();
            services.AddTransient<IOrderDomainService, OrderDomainService>();

            services.AddScoped<ISmsService, SmsService>();
            services.AddSingleton<Context>();

        }
    }
}
