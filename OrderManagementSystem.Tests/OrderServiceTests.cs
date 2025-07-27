using Moq;
using OrderManagementSystem.DTOs;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repositories;
using OrderManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace OrderManagementSystem.Tests
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> _mockOrderRepo;
        private readonly Mock<IProductRepository> _mockProductRepo;
        private readonly Mock<IInvoiceRepository> _mockInvoiceRepo;
        private readonly Mock<ICustomerRepository> _mockCustomerRepo;
        private readonly OrderService _orderService;

        // هذا الـ Constructor سيتم استدعاؤه قبل كل اختبار
        public OrderServiceTests()
        {
            // 1. إنشاء كائنات وهمية (Mocks) للـ Repositories
            _mockOrderRepo = new Mock<IOrderRepository>();
            _mockProductRepo = new Mock<IProductRepository>();
            _mockInvoiceRepo = new Mock<IInvoiceRepository>();
            _mockCustomerRepo = new Mock<ICustomerRepository>();

            // 2. إنشاء نسخة من OrderService مع تزويدها بالكائنات الوهمية
            _orderService = new OrderService(
                _mockOrderRepo.Object,
                _mockProductRepo.Object,
                _mockInvoiceRepo.Object,
                _mockCustomerRepo.Object
            );
        }

        [Fact] // علامة تدل على أن هذه دالة اختبار
        public async Task CreateOrderAsync_ShouldThrowException_WhenProductIsOutOfStock()
        {
            // Arrange (الإعداد)
            // -------------------
            // 1. إعداد بيانات الطلب
            var orderRequest = new CreateOrderRequest
            {
                CustomerId = 1,
                OrderItems = new List<OrderItemRequest> { new OrderItemRequest { ProductId = 1, Quantity = 10 } }
            };

            // 2. إعداد بيانات العميل والمنتج الوهمية
            var customer = new Customer { CustomerId = 1, Name = "Test Customer" };
            var product = new Product { ProductId = 1, Name = "Test Product", Price = 50, Stock = 5 }; // المخزون 5 فقط

            // 3. إخبار الكائنات الوهمية بما يجب أن ترجعه عند استدعائها
            _mockCustomerRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(customer);
            _mockProductRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(product);

            // Act & Assert (التنفيذ والتحقق)
            // ---------------------------------
            // نتوقع أن هذه الدالة سترمي استثناء (Exception) لأن الكمية المطلوبة (10) أكبر من المخزون (5)
            var exception = await Assert.ThrowsAsync<Exception>(() => _orderService.CreateOrderAsync(orderRequest));

            // التحقق من أن رسالة الخطأ صحيحة
            Assert.Equal($"Product '{product.Name}' is out of stock or does not exist.", exception.Message);
        }

        [Fact]
        public async Task CreateOrderAsync_ShouldApply10PercentDiscount_ForOrdersOver200()
        {
            // Arrange
            // ---------
            var orderRequest = new CreateOrderRequest
            {
                CustomerId = 1,
                PaymentMethod = "Credit Card",
                OrderItems = new List<OrderItemRequest> { new OrderItemRequest { ProductId = 1, Quantity = 5 } }
            };

            var customer = new Customer { CustomerId = 1 };
            var product = new Product { ProductId = 1, Name = "Laptop", Price = 50m, Stock = 10 }; // 5 * 50 = 250 (أكثر من 200)

            _mockCustomerRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(customer);
            _mockProductRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(product);

            // Act
            // -----
            var resultOrder = await _orderService.CreateOrderAsync(orderRequest);

            // Assert
            // --------
            // 1. التحقق من السعر الإجمالي بعد الخصم
            decimal expectedTotal = (5 * 50m) * 0.90m; // 250 * 0.90 = 225
            Assert.Equal(expectedTotal, resultOrder.TotalAmount);

            // 2. التحقق من أن المخزون تم تحديثه بشكل صحيح
            Assert.Equal(5, product.Stock); // 10 - 5 = 5

            // 3. التحقق من أن عملية إضافة الطلب تم استدعاؤها مرة واحدة
            _mockOrderRepo.Verify(repo => repo.AddAsync(It.IsAny<Order>()), Times.Once);

            // 4. التحقق من أن عملية إنشاء الفاتورة تم استدعاؤها مرة واحدة
            _mockInvoiceRepo.Verify(repo => repo.AddAsync(It.IsAny<Invoice>()), Times.Once);

            // 5. التحقق من أن عملية حفظ التغييرات تم استدعاؤها (مرتين في حالتنا: بعد الطلب وبعد الفاتورة)
            _mockOrderRepo.Verify(repo => repo.SaveChangesAsync(), Times.Once);
            _mockInvoiceRepo.Verify(repo => repo.SaveChangesAsync(), Times.Once);
        }
    }
}