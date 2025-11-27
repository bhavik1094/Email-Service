// <copyright file="IRepositoryManager.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

namespace EmailService.Repository.Interfaces
{
    /// <summary>
    /// Provides access to repository interfaces for managing email-related data.
    /// </summary>
    public interface IRepositoryManager
    {
        /// <summary>
        /// Gets the repository for managing email-related operations.
        /// </summary>
        IEmailRepository EmailRepository { get; }
    }
}
