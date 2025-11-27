// <copyright file="RetryOptions.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

namespace EmailService.Domain.Model
{
    /// <summary>
    /// Represents the retry options for an operation, including the maximum number of attempts
    /// and the interval between retries.
    /// </summary>
    public class RetryOptions
    {
        /// <summary>
        /// Gets or sets the maximum number of retry attempts.
        /// </summary>
        public int MaxAttempts { get; set; } = 5;

        /// <summary>
        /// Gets or sets the interval, in seconds, between retry attempts.
        /// </summary>
        public int RetryIntervalSeconds { get; set; } = 10;
    }
}
