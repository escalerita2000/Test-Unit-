using System;
using Moq;
using Xunit;
using OrderServiceLib;

namespace OrderServiceTests
{
    public class OrderServiceTests
    {
        private readonly Mock<IInventoryRepository> _repoMock;
        private readonly Mock<INotificationService>  _notifMock;
        private readonly OrderService                _service;

        public OrderServiceTests()
        {
            _repoMock  = new Mock<IInventoryRepository>();
            _notifMock = new Mock<INotificationService>();
            _service   = new OrderService(_repoMock.Object, _notifMock.Object);
        }

        // ─── Test 1 ──────────────────────────────────────────────────────────
        [Fact]
        public void PlaceOrder_ValidOrder_DecreasesStockAndSendsNotification()
        {
            // Arrange
            _repoMock.Setup(r => r.GetStock("prod-A")).Returns(10);

            // Act
            var order = _service.PlaceOrder("user-1", "prod-A", 3);

            // Assert — orden correcta
            Assert.Equal("user-1",     order.UserId);
            Assert.Equal("prod-A",     order.ProductId);
            Assert.Equal(3,            order.Quantity);
            Assert.Equal("confirmed",  order.Status);

            // Assert — DecreaseStock llamado exactamente una vez con los args correctos
            _repoMock.Verify(r => r.DecreaseStock("prod-A", 3), Times.Once);

            // Assert — SendConfirmation llamado exactamente una vez con los args correctos
            _notifMock.Verify(n => n.SendConfirmation("user-1", order.OrderId), Times.Once);
        }

        // ─── Test 2 ──────────────────────────────────────────────────────────
        [Fact]
        public void PlaceOrder_InsufficientStock_ThrowsException()
        {
            // Arrange: stock = 2, pedimos 5
            _repoMock.Setup(r => r.GetStock("prod-A")).Returns(2);

            // Act & Assert
            Assert.Throws<InsufficientStockException>(
                () => _service.PlaceOrder("user-1", "prod-A", 5));

            // DecreaseStock NUNCA debe haberse llamado
            _repoMock.Verify(r => r.DecreaseStock(It.IsAny<string>(), It.IsAny<int>()), Times.Never);

            // Tampoco se envía notificación
            _notifMock.Verify(n => n.SendConfirmation(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
        }

        // ─── Test 3 ──────────────────────────────────────────────────────────
        [Fact]
        public void PlaceOrder_InvalidQuantity_ThrowsException()
        {
            // Act & Assert — cantidad = 0
            Assert.Throws<ArgumentException>(
                () => _service.PlaceOrder("user-1", "prod-A", 0));

            // Act & Assert — cantidad negativa
            Assert.Throws<ArgumentException>(
                () => _service.PlaceOrder("user-1", "prod-A", -3));

            // GetStock nunca se llama si la validación falla antes
            _repoMock.Verify(r => r.GetStock(It.IsAny<string>()), Times.Never);
            _repoMock.Verify(r => r.DecreaseStock(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
        }

        // ─── Test 4 ──────────────────────────────────────────────────────────
        [Fact]
        public void PlaceOrder_OnSuccess_NotificationServiceCalledOnce()
        {
            // Arrange: stock suficiente para dos pedidos
            _repoMock.Setup(r => r.GetStock(It.IsAny<string>())).Returns(100);

            // Act
            _service.PlaceOrder("user-A", "prod-X", 1);
            _service.PlaceOrder("user-B", "prod-Y", 2);

            // sendConfirmation exactamente 2 veces (una por pedido)
            _notifMock.Verify(
                n => n.SendConfirmation(It.IsAny<string>(), It.IsAny<int>()),
                Times.Exactly(2));

            // Cada usuario recibió su notificación
            _notifMock.Verify(n => n.SendConfirmation("user-A", It.IsAny<int>()), Times.Once);
            _notifMock.Verify(n => n.SendConfirmation("user-B", It.IsAny<int>()), Times.Once);
        }

        // ─── Test extra: stock exacto (borde) ────────────────────────────────
        [Fact]
        public void PlaceOrder_ExactStock_Succeeds()
        {
            _repoMock.Setup(r => r.GetStock("prod-A")).Returns(5);

            var order = _service.PlaceOrder("user-1", "prod-A", 5);

            Assert.Equal("confirmed", order.Status);
            _repoMock.Verify(r => r.DecreaseStock("prod-A", 5), Times.Once);
        }
    }
}