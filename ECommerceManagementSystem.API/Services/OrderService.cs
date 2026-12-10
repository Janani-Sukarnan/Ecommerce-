using ECommerceManagementSystem.API.DTOs.Order;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services.Interface;

namespace ECommerceManagementSystem.API.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<CheckoutResponse> CheckoutAsync(
        int userId,
        string email,
        CheckoutRequest request)
    {
        if (userId <= 0 || string.IsNullOrWhiteSpace(email))
        {
            throw new InvalidOperationException(
                "Invalid authenticated user.");
        }

        await using var transaction =
            await _orderRepository.BeginTransactionAsync();

        var customer =
            await _orderRepository.GetCustomerByEmailAsync(email);

        if (customer == null)
        {
            throw new InvalidOperationException(
                "Customer account was not found.");
        }

        var address = await _orderRepository.GetAddressByIdAsync(
            request.AddressId,
            customer.CustomerId);

        if (address == null)
        {
            throw new InvalidOperationException(
                "Invalid delivery address.");
        }

        var cart = await _orderRepository.GetCartByUserIdAsync(userId);

        if (cart == null || !cart.CartItems.Any())
        {
            throw new InvalidOperationException(
                "Your cart is empty.");
        }

        decimal totalAmount = 0;

        foreach (var item in cart.CartItems)
        {
            if (item.Quantity <= 0)
            {
                throw new InvalidOperationException(
                    "Cart contains an invalid quantity.");
            }

            if (item.Product == null || !item.Product.IsActive)
            {
                throw new InvalidOperationException(
                    "Cart contains an unavailable product.");
            }

            if (item.Product.StockQuantity < item.Quantity)
            {
                throw new InvalidOperationException(
                    $"Insufficient stock for {item.Product.ProductName}.");
            }

            if (item.Product.Price < 0)
            {
                throw new InvalidOperationException(
                    "Product has an invalid price.");
            }

            totalAmount += item.Product.Price * item.Quantity;
        }

        var order = new Order
        {
            CustomerId = customer.CustomerId,
            AddressId = address.AddressId,
            OrderNumber =
                $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..8]}",
            OrderDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            TotalAmount = totalAmount,
            OrderStatus = "Confirmed",

            // Save a snapshot of the delivery address.
            ShippingAddressLine1 = address.AddressLine1,
            ShippingAddressLine2 = address.AddressLine2,
            ShippingCity = address.City,
            ShippingState = address.State,
            ShippingPostalCode = address.PostalCode,
            ShippingCountry = address.Country
        };

        foreach (var item in cart.CartItems)
        {
            var product = item.Product;

            var subTotal = product.Price * item.Quantity;

            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                SubTotal = subTotal
            });

            // Reserve the purchased inventory.
            product.StockQuantity -= item.Quantity;
        }

        // Record the initial order status.
        order.StatusHistory.Add(new OrderStatusHistory
        {
            PreviousStatus = null,
            NewStatus = "Confirmed",
            ChangedAt = DateTime.UtcNow,
            Remarks = "Order placed successfully."
        });

        // Simulated payment.
        var paymentStatus = "NotRequired";

        if (totalAmount > 0)
        {
            order.Payments.Add(new Payment
            {
                PaymentMethod = request.PaymentMethod.Trim(),
                Amount = totalAmount,
                PaymentStatus = "Successful",
                TransactionReference =
                    $"SIM-{Guid.NewGuid():N}",
                PaymentDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            });

            paymentStatus = "Successful";
        }

        await _orderRepository.AddOrderAsync(order);

        // Empty the cart after transferring its contents.
        await _orderRepository.RemoveCartItemsAsync(cart);

        // Persist order, payment, stock and cart changes together.
        await _orderRepository.SaveChangesAsync();

        await transaction.CommitAsync();

        return new CheckoutResponse
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            OrderStatus = order.OrderStatus,
            PaymentStatus = paymentStatus,

            Items = order.OrderItems.Select(item =>
                new OrderItemResponse
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    SubTotal = item.SubTotal
                }).ToList()
        };
    }
    public async Task<List<OrderHistoryResponse>> GetOrderHistoryAsync(
    int userId,
    string email)
    {
        var customer = await _orderRepository.GetCustomerByEmailAsync(email);

        if (customer == null)
            throw new InvalidOperationException("Customer not found.");

        var orders = await _orderRepository.GetOrderHistoryAsync(customer.CustomerId);

        return orders.Select(o => new OrderHistoryResponse
        {
            OrderId = o.OrderId,
            OrderNumber = o.OrderNumber,
            OrderDate = o.OrderDate,
            TotalAmount = o.TotalAmount,
            OrderStatus = o.OrderStatus
        }).ToList();
    }

    public async Task<OrderDetailsResponse?> GetOrderDetailsAsync(
        int userId,
        string email,
        int orderId)
    {
        var customer = await _orderRepository.GetCustomerByEmailAsync(email);

        if (customer == null)
            throw new InvalidOperationException("Customer not found.");

        var order = await _orderRepository.GetOrderDetailsAsync(
            orderId,
            customer.CustomerId);

        if (order == null)
            return null;

        return new OrderDetailsResponse
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            OrderStatus = order.OrderStatus,
            PaymentStatus = order.Payments
                .Select(p => p.PaymentStatus)
                .FirstOrDefault() ?? "NotRequired",
            ShippingAddressLine1 = order.ShippingAddressLine1,
            ShippingAddressLine2 = order.ShippingAddressLine2,
            ShippingCity = order.ShippingCity,
            ShippingState = order.ShippingState,
            ShippingPostalCode = order.ShippingPostalCode,
            ShippingCountry = order.ShippingCountry,
            Items = order.OrderItems.Select(i => new OrderItemResponse
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                SubTotal = i.SubTotal
            }).ToList()
        };
    }
}