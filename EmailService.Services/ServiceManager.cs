// <copyright file="ServiceManager.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Services.Interfaces;

namespace EmailService.Services
{
    /// <summary>
    /// Provides access to various services in the application.
    /// </summary>
    public class ServiceManager(IEmailService emailService) : IServiceManager
    {
        /// <summary>
        /// Gets the email service instance.
        /// </summary>
        public IEmailService EmailService { get; } = emailService;
    }
}
