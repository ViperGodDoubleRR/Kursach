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
    public class EfInteractionList : IInteractionListRepository
    {
        private readonly DbContextPGAEK _context;
        public EfInteractionList(DbContextPGAEK context)
        {
            _context=context;
        }
        public async Task<string> ToggleFriend(InteractionFriend list, CancellationToken cancellationToken)
        {
            var existing = await _context.Friends
                .FirstOrDefaultAsync(f => f.MyID == list.MyId && f.FriendID == list.OtherId, cancellationToken);

            if (existing != null)
            {
                _context.Friends.Remove(existing);
            }
            else
            {
                var friend = new Friends
                {
                    MyID = list.MyId,
                    FriendID = list.OtherId,
                };
                await _context.Friends.AddAsync(friend, cancellationToken);

            }
            await _context.SaveChangesAsync(cancellationToken);
            return existing==null ? "Пользователь был добавлен в список друзей" : "Пользователь был удален из  списка друзья";
        }
        public async Task<string> ToggleBlackList(InteractionFriend list, CancellationToken cancellationToken)
        {
            var existing = await _context.BlackList
                .FirstOrDefaultAsync(b => b.MyID == list.MyId && b.FriendID == list.OtherId, cancellationToken);

            if (existing != null)
            {
                _context.BlackList.Remove(existing);
            }
            else
            {
                var black = new BlackList
                {
                    MyID = list.MyId,
                    FriendID = list.OtherId,
                };
                await _context.BlackList.AddAsync(black, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);
            return existing==null ? "Пользователь был добавлен в черный список" : "Пользователь был удален из черного списка";
        }
        public async Task<GetUserInteractionList> GetUsersFriend(int id, CancellationToken cancellationToken = default)
        {
            var users = await _context.Friends
         .Where(f => f.MyID == id)
         .Join(
             _context.Users,
             f => f.FriendID,
             u => u.UserID ,
             (b, u) => new GetUserInteractionList.GetUserInteraction
             {
                 MyId = u.UserID,
                 Login = u.Login,
                 UserTag = u.TagUser
             }
         )
         .ToListAsync(cancellationToken);

            return new GetUserInteractionList
            {
                GetUsersInteractionList = users
            };
        }
    }
}
