using OnlineShoppingCentreWebForm.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace OnlineShoppingCentreWebForm.Repositories.Interfaces
{
    public interface ICartRepository
    {
        Task<Cart> GetCartAsync(string userId);
        Task AddToCartAsync(string userId, int productId, int quantity = 1);
        Task UpdateQuantityAsync(string userId, int productId, int quantity);
        Task RemoveFromCartAsync(string userId, int productId);
        Task ClearCartAsync(string userId);
        Task<int> GetCartItemCountAsync(string userId);
        int GetCartItemCount(string userId);
    }
}