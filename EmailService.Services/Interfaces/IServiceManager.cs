// <copyright file="IServiceManager.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

namespace EmailService.Services.Interfaces
{
    /// <summary>
    /// Provides access to various services in the application.
    /// </summary>
    public interface IServiceManager
    {
        /// <summary>
        /// Gets the email service for managing email-related operations.
        /// </summary>
        IEmailService EmailService { get; }
    }
}
