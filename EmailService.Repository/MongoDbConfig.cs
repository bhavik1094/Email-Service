// <copyright file="MongoDbConfig.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace EmailService.Repository
{
    /// <summary>
    /// Provides extension methods for configuring MongoDB services.
    /// </summary>
    public static class MongoDbConfig
    {
        /// <summary>
        /// Adds the MongoDB database to the service collection.
        /// </summary>
        /// <param name="services">The service collection to which the MongoDB database will be added.</param>
        /// <param name="configuration">The application configuration containing MongoDB settings.</param>
        /// <returns>The updated service collection.</returns>
        public static IServiceCollection AddMongoDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration["MongoDB:ConnectionString"];
            var databaseName = configuration["MongoDB:DatabaseName"];

            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);

            services.AddSingleton<IMongoDatabase>(database);

            return services;
        }
    }
}
