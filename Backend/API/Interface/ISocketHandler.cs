using API.Model;

using System.Threading.Tasks;

namespace API.Interface
{
    public interface ISocketHandler
    {
        string Entity { get; }
        Task<object?> HandleActionAsync(WebSocketMessage message);
    }
}