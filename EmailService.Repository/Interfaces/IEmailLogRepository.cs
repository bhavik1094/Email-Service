// <copyright file="IEmailLogRepository.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Domain.Model;

namespace EmailService.Repository.Interfaces
{
    /// <summary>
    /// Represents a repository for managing email logs.
    /// </summary>
    public interface IEmailLogRepository
    {
        /// <summary>
        /// Saves the specified email log asynchronously.
        /// </summary>
        /// <param name="log">The email log to save.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task SaveLogAsync(EmailLog log);
    }
}
