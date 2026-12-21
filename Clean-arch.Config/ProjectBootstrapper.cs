
using Clean_arch.Application.Products;
using Clean_arch.Contracts;
using Clean_arch.Domain.OrderAggregate.Services;
using Clean_arch.Domain.Orders.Repository;
using Clean_arch.Domain.Products.Repository;
using Clean_arch.Infrastructure;
using Clean_arch.Infrastructure.Persistent.Memory;
using Microsoft.Extensions.DependencyInjection;
using System;
using MediatR;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clean_arch.Application.Products.Create;
using Clean_arch.Application.Products.Edit;
using Clean_arch.Domain.UserAggregate;
using Clean_arch.Infrastructure.Persistent.EF.Users;
using Clean_arch.Infrastructure.Persistent.EF.Products;
using Clean_arch.Infrastructure.Persistent.EF.Orders;
using Clean_arch.Infrastructure.Persistent.EF;
using Microsoft.EntityFrameworkCore;
using Clean_arch.Query.Products.GetById;
using Clean_arch.Application.Shared;
using FluentValidation;
using MongoDB.Driver;
using Clean_arch.Query.Models.Products;
using Clean_arch.Query.Repositories;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;
using Clean_arch.Application.Users.Register;
using Clean_arch.Query.Models.Users;
using Clean_arch.Query.EventHandlers.User;

namespace Clean_arch.Config
{
    public class ProjectBootstrapper
    {
        public static void Init(IServiceCollection services, string connectionString)
        {

            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            services.AddTransient<IOrderRepository, OrderRepository>();
            services.AddTransient<IProductRepository, ProductRepository>();
            services.AddTransient<IUserRepository,UserRepository>();

            services.AddTransient<IProductQueryRepository, ProductQueryRepository>();
            services.AddScoped<IUserQueryRepository, UserQueryRepository>();

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(CommandValidationBehavior<,>));

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(
                    typeof(CreateProductCommandHandler).Assembly
                );
            });

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(UserRegisteredEventHandler).Assembly);
            });


            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(
                    typeof(GetProductByIdQueryHandler).Assembly
                );
            });

            services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
            typeof(RegisterUserCommand).Assembly));

            services.AddValidatorsFromAssembly(
                typeof(RegisterUserCommandValidator).Assembly);

            services.AddSingleton<IMongoClient, MongoClient>(option =>
            {
                return new MongoClient("mongodb://localhost:27017");
            });

            services.AddValidatorsFromAssembly(typeof(CreateProductCommandValidator).Assembly);
            services.AddDbContext<AppDbContext>(option =>
            {
                option.UseSqlServer(connectionString);
            });



            services.AddScoped<ISmsService, SmsService>();
            services.AddSingleton<Context>();

        }
    }
}
