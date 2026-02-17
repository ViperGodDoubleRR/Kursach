using System;
using System.Collections.Generic;
using System.Text;

using Contracts.DTO;

using Domain.Interface;
using Domain.Model;

using Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
namespace Infrastructure.EfRepository
{
    public  class EfMessageRepository : IMessageRepository
    {
        private readonly DbContextPGAEK _context;
        public EfMessageRepository(DbContextPGAEK context)
        {
            _context=context;
        }
        public async Task<bool> CreateMessage(CreateMessage message, CancellationToken cancellationToken)
        {
            var newMessage = new Message
            {
                Text = message.Text,
                ChatID = message.ChatId,
                SenderID = message.UserId,
                CreateTime = DateTime.UtcNow
            };

            _context.Messages.Add(newMessage);

            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
        public async Task<GetMessageChatList> GetMessageChat(int id,CancellationToken cancellationToken = default)
        {
            var messages = await _context.Messages
                .Where(m => m.ChatID == id)
                .Select(m => new GetMessageChatList.GetMessageChat
                {
                    MessageId = m.MessageID,
                    Text = m.Text,
                    CreateTime = m.CreateTime,
                    UserId = m.SenderID,
                })
                .ToListAsync(cancellationToken);

            return new GetMessageChatList
            {
                MessageChats = messages
            };
        }
        public async Task<bool> ClearMessage(int ChatId, CancellationToken cancellationToken = default)
        {
            var success = await _context.Messages
                .Where(ch => ch.ChatID == ChatId)
                .ExecuteDeleteAsync(cancellationToken);
            return success>0;
        }
        public async Task<bool> DeleteMessage(int MessageId, CancellationToken cancellationToken = default)
        {
            var success = await _context.Messages
                .Where(m => m.MessageID == MessageId)
                .ExecuteDeleteAsync(cancellationToken);
            return success>0;
        }
        public async Task<bool> ChangeMessage(ChangeMessage message, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Messages
                .FirstOrDefaultAsync(m => m.MessageID == message.MessageId, cancellationToken);

            if (entity == null)
                return false;

            entity.Text = message.Text;

            var result = await _context.SaveChangesAsync(cancellationToken);
            return result > 0;
        }

    }

}
