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
    public class EfChatRepository : IChatRepository
    {
        private readonly DbContextPGAEK _context;
        public EfChatRepository(DbContextPGAEK context)
        {
            _context=context;
        }
        public async Task<int> CreateChatDirect(CreateChatDirect chatDirect, CancellationToken cancellationToken)
        {
            if (chatDirect == null || chatDirect.Id.Count < 2)
                throw new ArgumentException("Для личного чата требуется минимум два пользователя");
            var directChats = _context.Chats
                .Include(c => c.ChatUsers)
                .Where(c => c.IsDirect);

            foreach (var chat in directChats)
            {
                var chatUserIds = chat.ChatUsers.Select(u => u.UserID).OrderBy(id => id).ToList();
                var newChatIds = chatDirect.Id.OrderBy(id => id).ToList();

                if (chatUserIds.SequenceEqual(newChatIds))
                {
                    return chat.ChatID;
                }
            }

            var newChat = new Chat
            {
                Name = chatDirect.Name,
                CreateTime = DateTime.UtcNow,
                IsPublic = false,
                IsDirect = true
            };

            foreach (var userId in chatDirect.Id)
            {
                newChat.ChatUsers.Add(new ChatUser
                {
                    UserID = userId,
                    IsAdmin = true
                });
            }

            _context.Chats.Add(newChat);
            await _context.SaveChangesAsync(cancellationToken);

            return newChat.ChatID;
        }
        public async Task<GetChatAll> GetChatAll(int userId, CancellationToken cancellationToken = default)
        {
            var chats = await _context.Chats
                .Where(c => c.ChatUsers.Any(u => u.UserID == userId)) // ← фильтрация по пользователю
                .Include(c => c.ChatUsers)
                .Select(c => new GetChatAll.ChatDto
                {
                    Id = c.ChatID,
                    Name = c.Name,
                    CreatedAt = c.CreateTime,
                    UserIds = c.ChatUsers.Select(cu => cu.UserID).ToList()
                })
                .ToListAsync(cancellationToken);

            return new GetChatAll
            {
                Chats = chats
            };
        }

        public async Task<bool> DeleteChat(int chatId, CancellationToken cancellationToken = default)
        {
            await _context.Messages
                .Where(m => m.ChatID == chatId)
                .ExecuteDeleteAsync(cancellationToken);

            var deletedChats = await _context.Chats
                .Where(c => c.ChatID == chatId)
                .ExecuteDeleteAsync(cancellationToken);

            return deletedChats > 0;
        }
        public async Task<ExportChatsList> ExportChats(int userId, CancellationToken cancellationToken = default)
        {

            var chats = await _context.Chats
    .Where(c => c.ChatUsers.Any(u => u.UserID == userId))
    .Include(c => c.Messages)
        .ThenInclude(m => m.Sender)
    .Select(c => new ExportChatsList.ExportChat
    {
        ChatName = c.Name,
        IsPublic = c.IsPublic,
        IsDirect = c.IsDirect,
        CreateTimeChat = c.CreateTime,

        List = c.Messages
            .OrderBy(m => m.CreateTime)
            .Select(m => new ExportChatsList.ExportMessage
            {
                Text = m.Text,
                CreateTimeMessage = m.CreateTime,
                NamePartner = m.Sender != null
                    ? m.Sender.Login ?? m.Sender.TagUser ?? $"User {m.SenderID}"
                    : $"User {m.SenderID}"
            })
            .ToList()
    })
    .ToListAsync(cancellationToken);


            return new ExportChatsList
            {
                List = chats
            };
        }
    }
}
