using Unsolid.Models;

namespace Unsolid.Services;

public class BusinessService
{
    public const decimal TaxRate = 0.08m;
    public const decimal ShippingFlatRate = 10.00m;
    public const decimal VipDiscountPercent = 0.10m;
    public const decimal LoyaltyBonusPercent = 0.05m;
    public const decimal MinOrderForFreeShipping = 100m;
    public const int VipThresholdOrders = 10;
    public const int MinOrderItemsForExtraShipping = 5;

    public static bool ValidateEmail(string email)
    {
        if (string.IsNullOrEmpty(email)) return false;
        if (!email.Contains("@")) return false;
        if (!email.Contains(".")) return false;
        return true;
    }

    public static bool ValidatePhone(string phone)
    {
        if (string.IsNullOrEmpty(phone)) return false;
        if (phone.Length < 10) return false;
        if (!phone.Any(char.IsDigit)) return false;
        return true;
    }

    public static decimal CalculateTax(decimal amount)
    {
        return amount * TaxRate;
    }

    public static decimal CalculateShipping(bool isVip, decimal orderTotal, int itemCount)
    {
        if (isVip) return 0;
        if (orderTotal >= MinOrderForFreeShipping) return 0;
        if (itemCount > MinOrderItemsForExtraShipping)
        {
            return ShippingFlatRate * 1.5m;
        }
        return ShippingFlatRate;
    }


    public static decimal ApplyVipDiscount(decimal amount, bool isVip)
    {
        return isVip ? amount * VipDiscountPercent : 0;
    }

    public static decimal ApplyLoyaltyBonus(decimal amount, int orderCount)
    {
        if (orderCount > 5)
        {
            return amount * LoyaltyBonusPercent;
        }
        return 0;
    }

    public static void ValidateProduct(string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new Exception("Product name is required");
        if (name.Length < 3)
            throw new Exception("Product name must be at least 3 characters");
        if (price <= 0)
            throw new Exception("Price must be greater than zero");
        if (price > 100000)
            throw new Exception("Price cannot exceed $100,000");
        if (stock < 0)
            throw new Exception("Stock cannot be negative");
    }

    public static void ValidateOrder(int customerId, List<OrderItemRequest> items, string ShippingAddress)
    {
        if (customerId <= 0)
        {
            throw new Exception("Customer ID is required");
        }
        if (items == null || items.Count == 0)
        {
            throw new Exception("Order must have at least one item");
        }
        if (string.IsNullOrWhiteSpace(ShippingAddress))
        {
            throw new Exception("Shipping address is required");
        }
    }

    public static void ValidateCustomer(string Name, string email, string phone)
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new Exception("Product name is required");

        if (string.IsNullOrWhiteSpace(email))
            throw new Exception("Email is required");

        if (ValidateEmail(email)) ;

        if (string.IsNullOrWhiteSpace(phone))
            throw new Exception("Phone is required");

        if (ValidatePhone(phone)) ;
    }


    public static Customer? ProcessCustomerUpgrade(Customer customer)
    {
        if (customer.TotalOrders >= VipThresholdOrders && !customer.IsVip)
        {
            customer.IsVip = true;
            customer.MembershipType = "Gold";
        }
        return customer;
    }
}






