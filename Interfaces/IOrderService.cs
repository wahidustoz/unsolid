using Unsolid.Models;

namespace Unsolid.Interfaces
{
    public interface IOrderService
    {
        Order CreateOrder(Models.OrderCreateRequest request);

    }
}
