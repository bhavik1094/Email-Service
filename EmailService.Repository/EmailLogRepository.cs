// <copyright file="EmailLogRepository.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Domain.Model;
using EmailService.Repository.Interfaces;

namespace EmailService.Repository.Repositories
{
    /// <summary>
    /// Repository for handling operations related to email logs.
    /// </summary>
    public class EmailLogRepository : IEmailLogRepository
    {
        /// <summary>
        /// Saves the email log asynchronously.
        /// </summary>
        /// <param name="log">The email log to save.</param>
        /// <returns>A task that represents the asynchronous save operation.</returns>
        public Task SaveLogAsync(EmailLog log)
        {
            // TEMPORARY MOCK
            return Task.CompletedTask;
        }
    }
}
