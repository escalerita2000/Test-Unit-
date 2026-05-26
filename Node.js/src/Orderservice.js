// ── Errores personalizados ─────────────────────────────────────────────────────

class InsufficientStockError extends Error {
  constructor(productId, requested, available) {
    super(
      `Stock insuficiente para el producto "${productId}". ` +
      `Solicitado: ${requested}, disponible: ${available}.`
    );
    this.name = 'InsufficientStockError';
  }
}

// ── Interfaces (contratos) ─────────────────────────────────────────────────────
// En JS los definimos como clases abstractas a modo de documentación.

class IInventoryRepository {
  getStock(productId)              { throw new Error('Not implemented'); }
  decreaseStock(productId, qty)    { throw new Error('Not implemented'); }
}

class INotificationService {
  sendConfirmation(userId, orderId) { throw new Error('Not implemented'); }
}

// ── OrderService ──────────────────────────────────────────────────────────────

class OrderService {
  /**
   * @param {IInventoryRepository} inventoryRepository
   * @param {INotificationService} notificationService
   */
  constructor(inventoryRepository, notificationService) {
    this.inventoryRepository = inventoryRepository;
    this.notificationService = notificationService;
    this._nextOrderId = 1;
  }

  /**
   * Coloca un pedido.
   * @param {string} userId
   * @param {string} productId
   * @param {number} quantity
   * @returns {{ orderId: number, userId: string, productId: string, quantity: number, status: string }}
   */
  placeOrder(userId, productId, quantity) {
    if (quantity <= 0) {
      throw new Error(`La cantidad debe ser mayor que 0. Recibido: ${quantity}`);
    }

    const stock = this.inventoryRepository.getStock(productId);

    if (stock < quantity) {
      throw new InsufficientStockError(productId, quantity, stock);
    }

    this.inventoryRepository.decreaseStock(productId, quantity);

    const orderId = this._nextOrderId++;
    this.notificationService.sendConfirmation(userId, orderId);

    return { orderId, userId, productId, quantity, status: 'confirmed' };
  }
}

module.exports = { OrderService, InsufficientStockError, IInventoryRepository, INotificationService };