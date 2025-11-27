// <copyright file="IRabbitMqConsumerService.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Domain.Model;
using MassTransit;

namespace EmailService.Services.Interfaces
{
    /// <summary>
    /// Defines the contract for the RabbitMQ consumer service.
    /// </summary>
    public interface IRabbitMqConsumerService : IConsumer<EmailQueued>
    {
    }
}
