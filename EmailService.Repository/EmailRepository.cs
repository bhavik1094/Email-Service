// <copyright file="EmailRepository.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Domain.Model;
using EmailService.Repository.Interfaces;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EmailService.Repository.Repositories
{
    /// <summary>
    /// Repository for managing email outbox operations in the database.
    /// </summary>
    public class EmailRepository : IEmailRepository
    {
        private readonly IMongoCollection<EmailOutbox> collection;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailRepository"/> class.
        /// </summary>
        /// <param name="database">The MongoDB database instance.</param>
        public EmailRepository(IMongoDatabase database)
        {
            this.collection = database.GetCollection<EmailOutbox>("email_outbox");

            var indexes = new List<CreateIndexModel<EmailOutbox>>
                {
                    new CreateIndexModel<EmailOutbox>(
                        Builders<EmailOutbox>.IndexKeys.Ascending(x => x.MessageId),
                        new CreateIndexOptions { Unique = true, Name = "ux_messageId" }),
                    new CreateIndexModel<EmailOutbox>(
                        Builders<EmailOutbox>.IndexKeys
                            .Ascending(x => x.Status)
                            .Ascending(x => x.CreatedAt),
                        new CreateIndexOptions { Name = "ix_status_createdAt" }),
                };

            this.collection.Indexes.CreateMany(indexes);
        }

        /// <summary>
        /// Creates a new email outbox entry in the database.
        /// </summary>
        /// <param name="email">The email outbox entry to create.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The created email outbox entry.</returns>
        public async Task<EmailOutbox> CreateAsync(EmailOutbox email, CancellationToken ct)
        {
            await this.collection.InsertOneAsync(email, cancellationToken: ct);
            return email;
        }

        /// <summary>
        /// Retrieves an email outbox entry by its message ID.
        /// </summary>
        /// <param name="messageId">The message ID of the email.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The email outbox entry if found; otherwise, null.</returns>
        public async Task<EmailOutbox?> GetByMessageIdAsync(string messageId, CancellationToken ct)
        {
            return await this.collection
                .Find(x => x.MessageId == messageId)
                .FirstOrDefaultAsync(ct);
        }

        /// <summary>
        /// Updates an existing email outbox entry in the database.
        /// </summary>
        /// <param name="email">The email outbox entry to update.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateAsync(EmailOutbox email, CancellationToken ct)
        {
            await this.collection.ReplaceOneAsync(x => x.Id == email.Id, email, cancellationToken: ct);
        }

        /// <summary>
        /// Retrieves a list of pending emails from the database.
        /// </summary>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A list of pending email outbox entries.</returns>
        public async Task<List<EmailOutbox>> GetPendingEmailsAsync(CancellationToken ct)
        {
            return await this.collection
                .Find(x => x.Status == EmailStatus.Queued || x.Status == EmailStatus.Retrying)
                .ToListAsync(ct);
        }
    }
}
