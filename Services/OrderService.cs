using Microsoft.EntityFrameworkCore;
using OnlineComputerPartShop.Data;
using OnlineComputerPartShop.Models;

namespace OnlineComputerPartShop.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Order> CreateOrderAsync(string userId, CheckoutDto checkoutDto, CartViewModel cart)
        {
            var order = new Order
            {
                UserId = userId,
                DeliveryAddress = checkoutDto.DeliveryAddress,
                PaymentMethod = checkoutDto.PaymentMethod,
                PaymentStatus = "Pending",
                OrderStatus = "Processing",
                SubTotal = cart.SubTotal,
                ShippingFee = cart.ShippingFee,
                TotalAmount = cart.Total,
                CreatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Add order items
            foreach (var item in cart.CartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price,
                    TotalPrice = item.Total
                };
                _context.OrderItems.Add(orderItem);
            }

            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order?> GetOrderAsync(int orderId, string userId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
        }

        public async Task<List<Order>> GetUserOrdersAsync(string userId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            order.OrderStatus = status;
            if (status == "Shipped") order.ShippedAt = DateTime.UtcNow;
            if (status == "Delivered") order.DeliveredAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ProcessPaymentAsync(int orderId, string paymentMethod, string paymentDetails)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            // Only mark as Paid for online payment methods
            if (paymentMethod == "CreditCard" || paymentMethod == "PayPal")
            {
                order.PaymentStatus = "Paid";
            }
            else
            {
                // For COD, keep as "Pending" or set to "Awaiting Payment"
                order.PaymentStatus = "Pending";
            }

            order.PaymentDetails = paymentDetails;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}