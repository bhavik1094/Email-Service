// <copyright file="ServiceCollectionExtensions.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Repository;
using EmailService.Repository.Interfaces;
using EmailService.Repository.Repositories;
using EmailService.Services;
using EmailService.Services.Interfaces;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmailService.Api.Extensions
{
    /// <summary>
    /// Provides extension methods for IServiceCollection to add dependencies for the Email Service.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds the required dependencies for the Email Service to the service collection.
        /// </summary>
        /// <param name="services">The service collection to which dependencies will be added.</param>
        /// <param name="config">The application configuration.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddEmailDependencies(
            this IServiceCollection services,
            IConfiguration config)
        {
            // MongoDB
            services.AddMongoDatabase(config);

            // Repositories
            services.AddScoped<IEmailRepository, EmailRepository>();
            services.AddScoped<IRepositoryManager, RepositoryManager>();

            // Services
            services.AddScoped<IEmailService, EmailService.Services.Services.EmailService>();
            services.AddScoped<IServiceManager, ServiceManager>();
            services.AddScoped<RabbitMqPublisherService>();

            // MassTransit + RabbitMQ
            services.AddMassTransit(x =>
            {
                x.AddConsumer<RabbitMqConsumerService>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(config["RabbitMQ:Host"] ?? "localhost", "/", h =>
                    {
                        h.Username(config["RabbitMQ:Username"] ?? string.Empty);
                        h.Password(config["RabbitMQ:Password"] ?? string.Empty);
                    });

                    cfg.ReceiveEndpoint("email-queue", e =>
                    {
                        e.ConfigureConsumer<RabbitMqConsumerService>(context);
                        e.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(10)));
                    });
                });
            });

            return services;
        }
    }
}
