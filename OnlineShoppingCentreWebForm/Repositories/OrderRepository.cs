using Microsoft.AspNet.Identity;
using OnlineShoppingCentreWebForm.Data;
using OnlineShoppingCentreWebForm.Helpers;
using OnlineShoppingCentreWebForm.Models;
using OnlineShoppingCentreWebForm.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShoppingCentreWebForm.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppEmailService _emailService;
        private readonly ApplicationUserManager _userManager;

        public OrderRepository(ApplicationDbContext context, IUnitOfWork unitOfWork, AppEmailService emailService, ApplicationUserManager userManager)
        {
            _context = context;
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _userManager = userManager;
        }

        public async Task<Order> CheckoutAsync(
            string userId,
            Address shippingAddress,
            string baseUrl,
            string paymentMethod = "Cash on Delivery")
        {
            if (shippingAddress == null)
                throw new ArgumentNullException("shippingAddress");

            if (String.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required.", "userId");

            if (String.IsNullOrWhiteSpace(paymentMethod))
                throw new ArgumentException("Payment method is required.", "paymentMethod");

            if (paymentMethod != "Cash on Delivery")
                throw new InvalidOperationException("The selected payment method is not supported.");

            ApplicationUser currentUser = null;
            Order order = null;
            List<CartItem> orderItems = null;
            List<OrderEmailItem> emailItems = null;

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                currentUser = await _userManager.FindByIdAsync(userId);

                var cart = await QueryableExtensions
                    .Include(_context.Carts, c => c.Items.Select(ci => ci.Product))
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null || !cart.Items.Any())
                    throw new InvalidOperationException("Cart is empty.");

                foreach (var item in cart.Items)
                {
                    if (item.Product.Stock < item.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Insufficient stock for '{item.Product.Name}'. Available: {item.Product.Stock}.");
                    }
                }

                emailItems = cart.Items.Select(item =>
                    new OrderEmailItem
                    {
                        ProductName = item.Product.Name,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product.Price,
                        Total = item.Product.Price * item.Quantity
                    }).ToList();

                orderItems = cart.Items.ToList();

                // Save shipping address.
                shippingAddress.UserId = userId;

                _context.Addresses.Add(shippingAddress);

                await _unitOfWork.SaveChangesAsync();

                // Create order.
                order = new Order
                {
                    UserId = userId,
                    AddressId = shippingAddress.Id,
                    Status = "Pending",
                    PaymentMethod = paymentMethod,
                    TotalAmount = orderItems.Sum(
                        ci => ci.Product.Price * ci.Quantity)
                };

                _context.Orders.Add(order);

                await _unitOfWork.SaveChangesAsync();

                // Create order items and update product stock.
                foreach (var cartItem in orderItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = cartItem.ProductId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.Product.Price
                    };

                    _context.OrderItems.Add(orderItem);

                    cartItem.Product.Stock -= cartItem.Quantity;
                }

                // Remove purchased items from cart.
                _context.CartItems.RemoveRange(orderItems);

                await _unitOfWork.SaveChangesAsync();

                // Commit the order before attempting to send the email.
                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }

            // Send confirmation email after successful order placement.
            // Email failure must not undo an already placed order.
            try
            {
                await SendConfirmation(
                    order,
                    emailItems,
                    currentUser,
                    shippingAddress,
                    baseUrl);
            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "Order confirmation email failed for Order ID {0}. Error: {1}",
                    order.Id,
                    ex.ToString());
            }

            return order;
        }

        private async Task<string> SendConfirmation(
            Order order,
            IEnumerable<OrderEmailItem> items,
            ApplicationUser currentUser,
            Address shippingAddress,
            string baseUrl)
        {
            if (currentUser == null || String.IsNullOrWhiteSpace(currentUser.Email))
            {
                throw new InvalidOperationException(
                    "Current user or email address not found.");
            }

            if (shippingAddress == null)
            {
                throw new ArgumentNullException("shippingAddress");
            }

            string fullName =
                $"{currentUser.FirstName} {currentUser.LastName}".Trim();

            if (String.IsNullOrWhiteSpace(fullName))
                fullName = currentUser.Email;

            string safeFullName = WebUtility.HtmlEncode(fullName);

            // Generate order items table.
            string itemsTable = GenerateOrderItemsTable(
                items,
                order.TotalAmount);

            // Generate shipping address section.
            string addressHtml = GenerateShippingAddressHtml(shippingAddress);

            // Encode payment method.
            string safePaymentMethod =
                WebUtility.HtmlEncode(order.PaymentMethod);

            string orderId = order.Id.ToString();

            // Use the website homepage as the email button destination.
            // This avoids using the old MVC route in the Web Forms application.
            string websiteUrl = String.IsNullOrWhiteSpace(baseUrl)
                ? "#"
                : WebUtility.HtmlEncode(baseUrl.TrimEnd('/'));

            string emailHtml = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <title>Order Confirmation</title>
                </head>
                
                <body style='margin:0; padding:0; background-color:#f5f6fb;
                             font-family:Arial, Helvetica, sans-serif; color:#333333;'>
                
                    <table width='100%' cellpadding='0' cellspacing='0'
                           style='background-color:#f5f6fb; padding:25px 10px;'>
                        <tr>
                            <td align='center'>
                
                                <table width='100%' cellpadding='0' cellspacing='0'
                                       style='max-width:650px; background-color:#ffffff;
                                              border-radius:12px; overflow:hidden;'>
                
                                    <!-- Header -->
                                    <tr>
                                        <td align='center'
                                            style='background-color:#110b47;
                                                   padding:30px 20px;'>
                
                                            <h1 style='margin:0; color:#ffffff;
                                                       font-size:25px; font-weight:700;'>
                                                Online Shopping Centre
                                            </h1>
                
                                            <p style='margin:9px 0 0; color:#dbeafe;
                                                      font-size:13px;'>
                                                Your Shopping, Our Priority
                                            </p>
                
                                        </td>
                                    </tr>
                
                                    <!-- Main Content -->
                                    <tr>
                                        <td style='padding:30px 25px;'>
                
                                            <h2 style='margin:0 0 15px;
                                                       color:#110b47; font-size:22px;'>
                                                Thank You for Your Order!
                                            </h2>
                
                                            <p style='font-size:15px; line-height:1.7;
                                                      color:#555555; margin:0 0 15px;'>
                                                Hello <strong>{safeFullName}</strong>,
                                            </p>
                
                                            <p style='font-size:14px; line-height:1.7;
                                                      color:#77758a; margin:0 0 25px;'>
                                                Your order has been successfully placed.
                                                We appreciate your purchase from
                                                <strong style='color:#110b47;'>
                                                    Online Shopping Centre
                                                </strong>.
                                                Here is a summary of your order.
                                            </p>
                
                                            <!-- Order ID -->
                                            <table width='100%' cellpadding='12' cellspacing='0'
                                                   style='background-color:#f5f6fb;
                                                          border-radius:8px; margin-bottom:25px;'>
                                                <tr>
                                                    <td style='font-size:14px; color:#77758a;'>
                                                        Order Reference
                                                    </td>
                
                                                    <td align='right'
                                                        style='font-size:15px; font-weight:bold;
                                                               color:#110b47;'>
                                                        #{orderId}
                                                    </td>
                                                </tr>
                                            </table>
                
                                            <!-- Order Items -->
                                            <h3 style='font-size:17px; color:#110b47;
                                                       margin:0 0 12px;'>
                                                Order Summary
                                            </h3>
                
                                            {itemsTable}
                
                                            <!-- Shipping Address -->
                                            <h3 style='font-size:17px; color:#110b47;
                                                       margin:30px 0 12px;'>
                                                Shipping Address
                                            </h3>
                
                                            {addressHtml}
                
                                            <!-- Payment Information -->
                                            <h3 style='font-size:17px; color:#110b47;
                                                       margin:30px 0 12px;'>
                                                Payment Information
                                            </h3>
                
                                            <table width='100%' cellpadding='12' cellspacing='0'
                                                   style='border:1px solid #e5e7eb;
                                                          border-radius:8px;
                                                          border-collapse:separate;'>
                
                                                <tr>
                                                    <td style='font-size:14px; color:#77758a;'>
                                                        Payment Method
                                                    </td>
                
                                                    <td align='right'
                                                        style='font-size:14px; font-weight:600;
                                                               color:#110b47;'>
                                                        {safePaymentMethod}
                                                    </td>
                                                </tr>
                
                                                <tr>
                                                    <td style='font-size:14px; color:#77758a;'>
                                                        Order Status
                                                    </td>
                
                                                    <td align='right'
                                                        style='font-size:14px; font-weight:600;
                                                               color:#2563eb;'>
                                                        {WebUtility.HtmlEncode(order.Status)}
                                                    </td>
                                                </tr>
                
                                                <tr>
                                                    <td style='font-size:15px; font-weight:bold;
                                                               color:#110b47;'>
                                                        Grand Total
                                                    </td>
                
                                                    <td align='right'
                                                        style='font-size:17px; font-weight:bold;
                                                               color:#2563eb;'>
                                                        {FormatEmailPrice(order.TotalAmount)}
                                                    </td>
                                                </tr>
                
                                            </table>
                
                                            <!-- Button -->
                                            <table width='100%' cellpadding='0' cellspacing='0'
                                                   style='margin-top:30px;'>
                                                <tr>
                                                    <td align='center'>
                
                                                        <a href='{websiteUrl}'
                                                           style='display:inline-block;
                                                                  background-color:#2563eb;
                                                                  color:#ffffff;
                                                                  padding:14px 30px;
                                                                  font-size:14px;
                                                                  font-weight:bold;
                                                                  text-decoration:none;
                                                                  border-radius:7px;'>
                                                            Continue Shopping
                                                        </a>
                
                                                    </td>
                                                </tr>
                                            </table>
                
                                            <p style='font-size:13px; color:#77758a;
                                                      line-height:1.7; margin:25px 0 0;'>
                                                Thank you for choosing us. We look forward
                                                to serving you again!
                                            </p>
                
                                            <p style='font-size:14px; color:#333333;
                                                      margin:20px 0 0;'>
                                                Best regards,<br>
                                                <strong style='color:#110b47;'>
                                                    Online Shopping Centre Team
                                                </strong>
                                            </p>
                
                                        </td>
                                    </tr>
                
                                    <!-- Footer -->
                                    <tr>
                                        <td align='center'
                                            style='background-color:#f5f6fb;
                                                   padding:20px 15px;'>
                
                                            <p style='margin:0; color:#77758a;
                                                      font-size:12px; line-height:1.6;'>
                                                This is an automated order confirmation email.
                                                Please do not reply directly to this message.
                                            </p>
                
                                            <p style='margin:10px 0 0; color:#77758a;
                                                      font-size:12px;'>
                                                &copy; {DateTime.UtcNow.Year}
                                                Online Shopping Centre. All rights reserved.
                                            </p>
                
                                        </td>
                                    </tr>
                
                                </table>
                
                            </td>
                        </tr>
                    </table>
                
                </body>
                </html>";

            var email = new EmailMessage
            {
                Subject = $"Order Confirmation - #{orderId}",
                HtmlContent = emailHtml,

                Recipients = new List<EmailRecipient>
                {
                    new EmailRecipient
                    {
                        Email = currentUser.Email,
                        Name = fullName
                    }
                }
            };

            await _emailService.SendEmailAsync(email);

            return "Email sent successfully.";
        }


        private string GenerateOrderItemsTable(
            IEnumerable<OrderEmailItem> items,
            decimal grandTotal)
        {
            var html = new StringBuilder();

            int serialNumber = 1;

            html.Append(@"
                <table width='100%' cellpadding='10' cellspacing='0'
                       style='border-collapse:collapse;
                              font-family:Arial, Helvetica, sans-serif;
                              font-size:13px;
                              border:1px solid #e5e7eb;'>

                    <thead>
                        <tr style='background-color:#f5f6fb;'>
                            <th style='border:1px solid #e5e7eb;
                                       color:#110b47;'>S.N</th>

                            <th style='border:1px solid #e5e7eb;
                                       color:#110b47; text-align:left;'>
                                Item Name
                            </th>

                            <th style='border:1px solid #e5e7eb;
                                       color:#110b47;'>Quantity</th>

                            <th style='border:1px solid #e5e7eb;
                                       color:#110b47; text-align:right;'>
                                Unit Price
                            </th>

                            <th style='border:1px solid #e5e7eb;
                                       color:#110b47; text-align:right;'>
                                Total
                            </th>
                        </tr>
                    </thead>

                    <tbody>
            ");

             foreach (var item in items)
             {
                 decimal itemTotal = item.Quantity * item.UnitPrice;

                 string safeProductName =
                     WebUtility.HtmlEncode(item.ProductName);

                 html.Append($@"
                    <tr>
                        <td style='border:1px solid #e5e7eb;
                                   text-align:center; color:#555555;'>
                            {serialNumber}
                        </td>

                        <td style='border:1px solid #e5e7eb;
                                   color:#333333;'>
                            {safeProductName}
                        </td>

                        <td style='border:1px solid #e5e7eb;
                                   text-align:center; color:#555555;'>
                            {item.Quantity}
                        </td>

                        <td style='border:1px solid #e5e7eb;
                                   text-align:right; color:#555555;'>
                            {FormatEmailPrice(item.UnitPrice)}
                        </td>

                        <td style='border:1px solid #e5e7eb;
                                   text-align:right; color:#555555;'>
                            {FormatEmailPrice(itemTotal)}
                        </td>
                    </tr>
                ");

                 serialNumber++;
             }

             html.Append($@"
                    <tr style='background-color:#f5f6fb;'>
                        <td colspan='4'
                            style='border:1px solid #e5e7eb;
                                   text-align:right;
                                   color:#110b47;
                                   font-weight:bold;'>
                            Grand Total
                        </td>

                        <td style='border:1px solid #e5e7eb;
                                   text-align:right;
                                   color:#2563eb;
                                   font-weight:bold;'>
                            {FormatEmailPrice(grandTotal)}
                        </td>
                    </tr>

                    </tbody>
                </table>
            ");

            return html.ToString();
        }

        private string GenerateShippingAddressHtml(Address address)
        {
            string street = WebUtility.HtmlEncode(address.Street ?? "");
            string city = WebUtility.HtmlEncode(address.City ?? "");
            string state = WebUtility.HtmlEncode(address.State ?? "");
            string zipCode = WebUtility.HtmlEncode(address.ZipCode ?? "");
            string country = WebUtility.HtmlEncode(address.Country ?? "");

            return $@"
                <table width='100%' cellpadding='12' cellspacing='0'
                       style='border:1px solid #e5e7eb;
                              border-radius:8px;
                              border-collapse:separate;
                              font-size:14px;'>

                    <tr>
                        <td style='color:#77758a; width:35%;'>
                            Street Address
                        </td>

                        <td style='color:#333333; font-weight:600;'>
                            {street}
                        </td>
                    </tr>

                    <tr>
                        <td style='color:#77758a;'>
                            City
                        </td>

                        <td style='color:#333333; font-weight:600;'>
                            {city}
                        </td>
                    </tr>

                    <tr>
                        <td style='color:#77758a;'>
                            State / Province
                        </td>

                        <td style='color:#333333; font-weight:600;'>
                            {state}
                        </td>
                    </tr>

                    <tr>
                        <td style='color:#77758a;'>
                            ZIP / Postal Code
                        </td>

                        <td style='color:#333333; font-weight:600;'>
                            {zipCode}
                        </td>
                    </tr>

                    <tr>
                        <td style='color:#77758a;'>
                            Country
                        </td>

                        <td style='color:#333333; font-weight:600;'>
                            {country}
                        </td>
                    </tr>

                </table>
            ";
        }

        private string FormatEmailPrice(decimal amount)
        {
            NumberFormatInfo numberFormat = new NumberFormatInfo
            {
                NumberDecimalDigits = 2,
                NumberDecimalSeparator = ".",
                NumberGroupSeparator = ",",
                NumberGroupSizes = new int[] { 3, 2 }
            };

            return "Rs. " + amount.ToString("N2", numberFormat);
        }


        public async Task<PaginatedList<Order>> GetUserOrdersAsync(string userId, int page, int pageSize)
        {
            var query = _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .Include("Items");

            return await PaginatedList<Order>.CreateAsync(query, page, pageSize);
        }

        public async Task<Order> GetOrderDetailsAsync(int orderId, string userId)
        {
            return await _context.Orders
                .Include("Items.Product")
                .Include("Address")
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
        }

        public Task<PaginatedList<Order>> GetAllOrdersAsync(
            string status,
            int page,
            int pageSize)
        {
            return GetAllOrdersAsync(status, null, page, pageSize);
        }

        public async Task<PaginatedList<Order>> GetAllOrdersAsync(
            string status,
            string customerId,
            int page,
            int pageSize)
        {
            var query = _context.Orders
                .Include(o => o.User)
                .Include(o => o.Items)
                .AsQueryable();

            // Filter by order status.
            if (!string.IsNullOrWhiteSpace(status) &&
                !status.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(o => o.Status == status);
            }

            // Filter by customer.
            if (!string.IsNullOrWhiteSpace(customerId))
            {
                query = query.Where(o => o.UserId == customerId);
            }

            query = query.OrderByDescending(o => o.CreatedAt);

            return await PaginatedList<Order>.CreateAsync(
                query,
                page,
                pageSize);
        }

        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            return await _context.Orders
                .Include("Items.Product")
                .Include("Address")
                .Include("User")
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.Status = status;
            }
        }

        private class OrderEmailItem
        {
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal Total { get; set; }
        }
    }
}