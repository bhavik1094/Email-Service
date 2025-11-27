// <copyright file="RabbitMqPublisherService.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Domain.Model;
using EmailService.Services.Interfaces;
using MassTransit;
using System.Threading;
using System.Threading.Tasks;

namespace EmailService.Services
{
    /// <summary>
    /// Service responsible for publishing messages to RabbitMQ using MassTransit.
    /// </summary>
    public class RabbitMqPublisherService : IRabbitMqPublisherService
    {
        private readonly IPublishEndpoint publisher;

        /// <summary>
        /// Initializes a new instance of the <see cref="RabbitMqPublisherService"/> class.
        /// </summary>
        /// <param name="publisher">The publish endpoint used to send messages to RabbitMQ.</param>
        public RabbitMqPublisherService(IPublishEndpoint publisher) => this.publisher = publisher;

        /// <summary>
        /// Publishes a message to RabbitMQ.
        /// </summary>
        /// <param name="message">The message to be published.</param>
        /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public Task PublishAsync(EmailQueued message, CancellationToken ct)
        {
            return this.publisher.Publish(message, ct);
        }
    }
}
