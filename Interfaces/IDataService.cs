using Unsolid.Models;

namespace Unsolid.Interfaces
{
    public interface IDataService
    {
        Product GetProduct(int id);
        Customer GetCustomer(int id);
        Order GetOrder(int id);
        List<Product> GetProducts();
        List<Order> GetOrders();
        void AddProduct(Product product);
        void AddCustomer(Customer customer);
        void AddOrder(Order order);
    }
}
