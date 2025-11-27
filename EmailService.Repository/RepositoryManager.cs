// <copyright file="RepositoryManager.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Repository.Interfaces;

namespace EmailService.Repository
{
    /// <summary>
    /// Provides access to repository interfaces for managing email-related data.
    /// </summary>
    public class RepositoryManager(IEmailRepository emailRepository) : IRepositoryManager
    {
        /// <summary>
        /// Gets the email repository instance.
        /// </summary>
        public IEmailRepository EmailRepository { get; } = emailRepository;
    }
}
