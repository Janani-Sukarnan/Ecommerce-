
using ECommerceManagementSystem.API.DTOs.Order;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services.Interface;
using Microsoft.Extensions.Logging;

namespace ECommerceManagementSystem.API.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository orderRepository,
        ILogger<OrderService> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task<CheckoutResponse> CheckoutAsync(
        int userId,
        string email,
        CheckoutRequest request)
    {
        if (userId <= 0 || string.IsNullOrWhiteSpace(email))
        {
            _logger.LogWarning(
                "Checkout rejected because authenticated user details are invalid. UserId: {UserId}",
                userId);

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

        var cart = await _orderRepository.GetCartByUserIdAsync(userId);

        if (cart == null || !cart.CartItems.Any())
        {
            _logger.LogWarning(
                "Checkout rejected because the cart is empty. UserId: {UserId}",
                userId);

            throw new InvalidOperationException(
                "Your cart is empty.");
        }

        // Validate cart items and calculate the total amount.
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

            if (item.Product.Inventory is null)
            {
                throw new InvalidOperationException(
                    $"Inventory record is missing for {item.Product.ProductName}.");
            }

            if (item.Product.Inventory.AvailableStock < item.Quantity)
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

        // Create delivery address.
        var address = new Address
        {
            CustomerId = customer.CustomerId,
            AddressLine1 = request.AddressLine1.Trim(),
            AddressLine2 = request.AddressLine2?.Trim(),
            City = request.City.Trim(),
            State = request.State.Trim(),
            PostalCode = request.PostalCode.Trim(),
            Country = request.Country.Trim(),
            IsDefault = false,
            CreatedAt = DateTime.UtcNow
        };

        await _orderRepository.AddAddressAsync(address);

        // Save the address first to generate its AddressId.
        await _orderRepository.SaveChangesAsync();

        // Create order.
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

        // Add order items and reserve inventory.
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
            product.Inventory!.AvailableStock -= item.Quantity;
            product.Inventory.LastUpdated = DateTime.UtcNow;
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
                TransactionReference = $"SIM-{Guid.NewGuid():N}",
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

        _logger.LogInformation(
            "Order checkout completed. OrderId: {OrderId}, UserId: {UserId}, TotalAmount: {TotalAmount}",
            order.OrderId,
            userId,
            totalAmount);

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
        var customer =
            await _orderRepository.GetCustomerByEmailAsync(email);

        if (customer == null)
        {
            throw new InvalidOperationException("Customer not found.");
        }

        var orders =
            await _orderRepository.GetOrderHistoryAsync(customer.CustomerId);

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
        var customer =
            await _orderRepository.GetCustomerByEmailAsync(email);

        if (customer == null)
        {
            throw new InvalidOperationException("Customer not found.");
        }

        var order = await _orderRepository.GetOrderDetailsAsync(
            orderId,
            customer.CustomerId);

        if (order == null)
        {
            return null;
        }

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

    public async Task CancelOrderAsync(
        int userId,
        string email,
        int orderId)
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
            throw new InvalidOperationException("Customer not found.");
        }

        var order = await _orderRepository.GetOrderForCancellationAsync(
            orderId,
            customer.CustomerId);

        if (order == null)
        {
            throw new KeyNotFoundException("Order not found.");
        }

        if (order.OrderStatus != "Pending" &&
            order.OrderStatus != "Confirmed")
        {
            throw new InvalidOperationException(
                "This order can no longer be cancelled.");
        }

        // Restore inventory.
        foreach (var item in order.OrderItems)
        {
            if (item.Product.Inventory is null)
            {
                throw new InvalidOperationException(
                    $"Inventory record is missing for {item.Product.ProductName}.");
            }

            item.Product.StockQuantity += item.Quantity;

            item.Product.Inventory.AvailableStock += item.Quantity;
            item.Product.Inventory.LastUpdated = DateTime.UtcNow;
        }

        var previousStatus = order.OrderStatus;
        order.OrderStatus = "Cancelled";

        // Update simulated payment status.
        foreach (var payment in order.Payments)
        {
            if (payment.PaymentStatus == "Successful")
            {
                payment.PaymentStatus = "Refunded";
            }
        }

        // Record cancellation history.
        order.StatusHistory.Add(new OrderStatusHistory
        {
            PreviousStatus = previousStatus,
            NewStatus = "Cancelled",
            ChangedAt = DateTime.UtcNow,
            Remarks = "Order cancelled by customer."
        });

        await _orderRepository.SaveChangesAsync();

        await transaction.CommitAsync();

        _logger.LogInformation(
            "Order cancelled and inventory restored. OrderId: {OrderId}, UserId: {UserId}",
            orderId,
            userId);
    }

    public async Task UpdateOrderStatusAsync(
        int orderId,
        string newStatus)
    {
        var allowedStatuses = new[]
        {
            "Processing",
            "Shipped",
            "Delivered"
        };

        if (!allowedStatuses.Contains(newStatus))
        {
            throw new InvalidOperationException("Invalid order status.");
        }

        await using var transaction =
            await _orderRepository.BeginTransactionAsync();

        var order =
            await _orderRepository.GetOrderForStatusUpdateAsync(orderId);

        if (order == null)
        {
            throw new KeyNotFoundException("Order not found.");
        }

        var validTransitions = new Dictionary<string, string[]>
        {
            ["Confirmed"] = new[] { "Processing" },
            ["Processing"] = new[] { "Shipped" },
            ["Shipped"] = new[] { "Delivered" }
        };

        if (!validTransitions.TryGetValue(
                order.OrderStatus, out var nextStatuses) ||
            !nextStatuses.Contains(newStatus))
        {
            throw new InvalidOperationException(
                $"Cannot change order status from {order.OrderStatus} to {newStatus}.");
        }

        var previousStatus = order.OrderStatus;
        order.OrderStatus = newStatus;

        order.StatusHistory.Add(new OrderStatusHistory
        {
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            ChangedAt = DateTime.UtcNow,
            Remarks = "Order status updated by administrator."
        });

        await _orderRepository.SaveChangesAsync();

        await transaction.CommitAsync();

        _logger.LogInformation(
            "Order status updated. OrderId: {OrderId}, PreviousStatus: {PreviousStatus}, NewStatus: {NewStatus}",
            orderId,
            previousStatus,
            newStatus);
    }
    public async Task<List<AdminOrderResponse>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllOrdersAsync();

        return orders.Select(o => new AdminOrderResponse
        {
            OrderId = o.OrderId,
            OrderNumber = o.OrderNumber,
            OrderDate = o.OrderDate,
            TotalAmount = o.TotalAmount,
            OrderStatus = o.OrderStatus,
            CustomerId = o.CustomerId,
            CustomerName = $"{o.Customer.FirstName} {o.Customer.LastName}",
            CustomerEmail = o.Customer.Email
        }).ToList();
    }
}
