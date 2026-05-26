using System;

namespace OrderServiceLib
{
    // ── Interfaces (contratos) ────────────────────────────────────────────────

    public interface IInventoryRepository
    {
        int GetStock(string productId);
        void DecreaseStock(string productId, int quantity);
    }

    public interface INotificationService
    {
        void SendConfirmation(string userId, int orderId);
    }

    // ── Excepción de dominio ──────────────────────────────────────────────────

    public class InsufficientStockException : Exception
    {
        public InsufficientStockException(string productId, int requested, int available)
            : base($"Stock insuficiente para '{productId}'. Solicitado: {requested}, disponible: {available}.")
        { }
    }

    // ── Modelo de orden ───────────────────────────────────────────────────────

    public class Order
    {
        public int OrderId   { get; init; }
        public string UserId    { get; init; } = string.Empty;
        public string ProductId { get; init; } = string.Empty;
        public int Quantity  { get; init; }
        public string Status    { get; init; } = "confirmed";
    }

    // ── OrderService ──────────────────────────────────────────────────────────

    public class OrderService
    {
        private readonly IInventoryRepository _inventoryRepository;
        private readonly INotificationService _notificationService;
        private int _nextOrderId = 1;

        public OrderService(
            IInventoryRepository inventoryRepository,
            INotificationService notificationService)
        {
            _inventoryRepository = inventoryRepository;
            _notificationService = notificationService;
        }

        /// <summary>
        /// Coloca un pedido verificando stock y enviando notificación.
        /// </summary>
        public Order PlaceOrder(string userId, string productId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException($"La cantidad debe ser mayor que 0. Recibido: {quantity}.", nameof(quantity));

            int stock = _inventoryRepository.GetStock(productId);

            if (stock < quantity)
                throw new InsufficientStockException(productId, quantity, stock);

            _inventoryRepository.DecreaseStock(productId, quantity);

            int orderId = _nextOrderId++;
            _notificationService.SendConfirmation(userId, orderId);

            return new Order
            {
                OrderId   = orderId,
                UserId    = userId,
                ProductId = productId,
                Quantity  = quantity,
                Status    = "confirmed"
            };
        }
    }
}