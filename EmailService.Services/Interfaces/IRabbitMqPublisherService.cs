// <copyright file="IRabbitMqPublisherService.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Domain.Model;
using System.Threading;
using System.Threading.Tasks;

namespace EmailService.Services.Interfaces
{
    /// <summary>
    /// Defines the contract for a RabbitMQ publisher service.
    /// </summary>
    public interface IRabbitMqPublisherService
    {
        /// <summary>
        /// Publishes an email message to RabbitMQ.
        /// </summary>
        /// <param name="message">The email message to be published.</param>
        /// <param name="ct">The cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task PublishAsync(EmailQueued message, CancellationToken ct);
    }
}
