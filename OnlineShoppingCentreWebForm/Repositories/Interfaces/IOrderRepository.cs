using OnlineShoppingCentreWebForm.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using OnlineShoppingCentreWebForm.Helpers;

namespace OnlineShoppingCentreWebForm.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order> CheckoutAsync(
            string userId,
            Address shippingAddress,
            string baseUrl,
            string paymentMethod = "Cash on Delivery");
        Task<PaginatedList<Order>> GetUserOrdersAsync(string userId, int page, int pageSize);
        Task<Order> GetOrderDetailsAsync(int orderId, string userId);
        Task<PaginatedList<Order>> GetAllOrdersAsync(string status, int page, int pageSize);
        Task<PaginatedList<Order>> GetAllOrdersAsync(
            string status,
            string customerId,
            int page,
            int pageSize);
        Task<Order> GetOrderByIdAsync(int orderId);
        Task UpdateOrderStatusAsync(int orderId, string status);
    }
}