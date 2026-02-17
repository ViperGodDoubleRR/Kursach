using API.Interface;
using API.Model;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Model
{
    public class SocketRouter
    {
        private readonly IEnumerable<ISocketHandler> _handlers;

        public SocketRouter(IEnumerable<ISocketHandler> handlers)
        {
            _handlers = handlers;
        }

        public async Task<object?> RouteAsync(WebSocketMessage message)
        {
            var handler = _handlers.FirstOrDefault(h =>
                h.Entity.Equals(message.Entity, StringComparison.OrdinalIgnoreCase));

            if (handler == null)
                return new { error = $"No handler for entity: {message.Entity}" };

            return await handler.HandleActionAsync(message);
        }
    }
}