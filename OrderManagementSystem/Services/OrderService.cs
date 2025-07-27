using OrderManagementSystem.DTOs;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrderManagementSystem.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly ICustomerRepository _customerRepository; // <-- هذا السطر يجب أن يكون موجوداً

        // !! هذا هو الجزء الذي يسبب الخطأ. يجب أن يبدو هكذا !!
        public OrderService(
            IOrderRepository orderRepository,
            IProductRepository productRepository,
            IInvoiceRepository invoiceRepository,
            ICustomerRepository customerRepository) // <-- يجب أن يقبل 4 arguments
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _invoiceRepository = invoiceRepository;
            _customerRepository = customerRepository; // <-- يجب أن يتم تعيينه هنا
        }

        public async Task<Order> CreateOrderAsync(CreateOrderRequest request)
        {
            // التحقق من وجود العميل
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId);
            if (customer == null)
            {
                throw new Exception($"Customer with ID {request.CustomerId} not found.");
            }

            var orderItems = new List<OrderItem>();
            var initialTotalAmount = 0m;

            // ... (باقي الكود يبقى كما هو)
            foreach (var itemRequest in request.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(itemRequest.ProductId);
                if (product == null || product.Stock < itemRequest.Quantity)
                {
                    throw new Exception($"Product '{product?.Name ?? "ID: " + itemRequest.ProductId}' is out of stock or does not exist.");
                }

                orderItems.Add(new OrderItem
                {
                    ProductId = itemRequest.ProductId,
                    Quantity = itemRequest.Quantity,
                    UnitPrice = product.Price,
                    Discount = 0
                });

                initialTotalAmount += product.Price * itemRequest.Quantity;

                product.Stock -= itemRequest.Quantity;
                _productRepository.Update(product);
            }

            var discountPercentage = initialTotalAmount > 200 ? 0.10m : (initialTotalAmount > 100 ? 0.05m : 0m);
            var finalTotalAmount = initialTotalAmount * (1 - discountPercentage);

            var order = new Order
            {
                CustomerId = request.CustomerId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = finalTotalAmount,
                PaymentMethod = request.PaymentMethod,
                Status = OrderStatus.Pending,
                OrderItems = orderItems
            };

            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();

            var invoice = new Invoice
            {
                OrderId = order.OrderId,
                InvoiceDate = DateTime.UtcNow,
                TotalAmount = order.TotalAmount
            };
            await _invoiceRepository.AddAsync(invoice);
            await _invoiceRepository.SaveChangesAsync();

            return order;
        }
    }
}