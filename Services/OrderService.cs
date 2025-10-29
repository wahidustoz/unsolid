using Unsolid.Interfaces;
using Unsolid.Models;
using Unsolid.Services;

namespace Unsolid.Services
{
    public class OrderService : IOrderService
    {
        private readonly IDataService dataService;
        public OrderService(IDataService DataService)
        {
            dataService = DataService;
        }
        public Order CreateOrder(Models.OrderCreateRequest request)
        {
            var customer = dataService.GetCustomer(request.CustomerId);
            if (customer == null)
            {
                throw new KeyNotFoundException("Customer not found");
            }

            decimal subtotal = 0;
            var orderItems = new List<Models.OrderItem>();

            foreach (var item in request.Items)
            {
                var product = dataService.GetProduct(item.ProductId);
                if (product == null)
                {
                   throw new Exception ($"Product {item.ProductId} not found");
                }
                if (product.Stock < item.Quantity)
                {
                    throw new Exception($"Insufficient stock for product {product.Name}");
                }
                if (!product.IsActive)
                {
                    throw new Exception($"Product {product.Name} is not active");
                }

                decimal unitPrice = product.Price * (1 - product.Discount / 100);
                decimal itemSubtotal = unitPrice * item.Quantity;
                subtotal += itemSubtotal;

                orderItems.Add(new Models.OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice,
                    Subtotal = itemSubtotal
                });

                product.Stock -= item.Quantity;
            }

            decimal tax = BusinessService.CalculateTax(subtotal);
            decimal shipping = BusinessService.CalculateShipping(customer.IsVip, subtotal, orderItems.Count);

            decimal discountAmount = 0;
            if (customer.IsVip)
            {
                discountAmount = BusinessService.ApplyVipDiscount(subtotal, true);
            }

            decimal loyaltyBonus = BusinessService.ApplyLoyaltyBonus(subtotal, customer.TotalOrders);

            decimal total = subtotal + tax + shipping - discountAmount - loyaltyBonus;

            var order = new Models.Order
            {
                Id = 0,
                CustomerId = request.CustomerId,
                Items = orderItems,
                Total = total,
                Tax = tax,
                Shipping = shipping,
                Status = "Pending",
                OrderDate = DateTime.Now,
                ShippedDate = null,
                ShippingAddress = request.ShippingAddress,
                DiscountAmount = discountAmount + loyaltyBonus
            };

            dataService.AddOrder(order);
            customer.TotalOrders++;
            customer.TotalSpent += total;

            BusinessService.ProcessCustomerUpgrade(customer);

            return order;



        }


    }
}
