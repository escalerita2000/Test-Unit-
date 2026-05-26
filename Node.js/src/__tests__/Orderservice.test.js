const { OrderService, InsufficientStockError } = require('../OrderService');

describe('OrderService.placeOrder', () => {
  let mockRepo;
  let mockNotification;
  let service;

  beforeEach(() => {
    // Mocks manuales — Jest espía cada método
    mockRepo = {
      getStock: jest.fn(),
      decreaseStock: jest.fn(),
    };
    mockNotification = {
      sendConfirmation: jest.fn(),
    };
    service = new OrderService(mockRepo, mockNotification);
  });

  // ─── Test 1 ─────────────────────────────────────────────────────────────────
  test('placeOrder_ValidOrder_DecreasesStockAndSendsNotification', () => {
    // Arrange
    mockRepo.getStock.mockReturnValue(10);
    const userId = 'user-1';
    const productId = 'prod-A';
    const quantity = 3;

    // Act
    const order = service.placeOrder(userId, productId, quantity);

    // Assert — objeto orden correcto
    expect(order).toMatchObject({
      userId,
      productId,
      quantity,
      status: 'confirmed',
    });
    expect(typeof order.orderId).toBe('number');

    // Assert — decreaseStock llamado con los argumentos correctos
    expect(mockRepo.decreaseStock).toHaveBeenCalledTimes(1);
    expect(mockRepo.decreaseStock).toHaveBeenCalledWith(productId, quantity);

    // Assert — notificación enviada exactamente una vez con los argumentos correctos
    expect(mockNotification.sendConfirmation).toHaveBeenCalledTimes(1);
    expect(mockNotification.sendConfirmation).toHaveBeenCalledWith(userId, order.orderId);
  });

  // ─── Test 2 ─────────────────────────────────────────────────────────────────
  test('placeOrder_InsufficientStock_ThrowsException', () => {
    // Arrange: stock = 2, pedimos 5
    mockRepo.getStock.mockReturnValue(2);

    // Act & Assert
    expect(() => service.placeOrder('user-1', 'prod-A', 5))
      .toThrow(InsufficientStockError);

    // decreaseStock NUNCA debe haberse llamado
    expect(mockRepo.decreaseStock).not.toHaveBeenCalled();

    // Tampoco se envía notificación
    expect(mockNotification.sendConfirmation).not.toHaveBeenCalled();
  });

  // ─── Test 3 ─────────────────────────────────────────────────────────────────
  test('placeOrder_InvalidQuantity_ThrowsException', () => {
    // Arrange: quantity <= 0
    mockRepo.getStock.mockReturnValue(10);

    expect(() => service.placeOrder('user-1', 'prod-A', 0))
      .toThrow('La cantidad debe ser mayor que 0');

    expect(() => service.placeOrder('user-1', 'prod-A', -3))
      .toThrow('La cantidad debe ser mayor que 0');

    // Nunca se consulta ni modifica el inventario
    expect(mockRepo.getStock).not.toHaveBeenCalled();
    expect(mockRepo.decreaseStock).not.toHaveBeenCalled();
  });

  // ─── Test 4 ─────────────────────────────────────────────────────────────────
  test('placeOrder_OnSuccess_NotificationServiceCalledOnce', () => {
    // Arrange: dos pedidos distintos
    mockRepo.getStock.mockReturnValue(100);

    service.placeOrder('user-A', 'prod-X', 1);
    service.placeOrder('user-B', 'prod-Y', 2);

    // sendConfirmation debe haber sido llamado exactamente una vez por pedido
    expect(mockNotification.sendConfirmation).toHaveBeenCalledTimes(2);

    // Verificamos que cada llamada tuvo el userId correcto
    expect(mockNotification.sendConfirmation.mock.calls[0][0]).toBe('user-A');
    expect(mockNotification.sendConfirmation.mock.calls[1][0]).toBe('user-B');
  });

  // ─── Test extra: stock exacto (borde) ────────────────────────────────────────
  test('placeOrder_ExactStock_Succeeds', () => {
    // stock == quantity → debe funcionar
    mockRepo.getStock.mockReturnValue(5);
    const order = service.placeOrder('user-1', 'prod-A', 5);
    expect(order.status).toBe('confirmed');
    expect(mockRepo.decreaseStock).toHaveBeenCalledWith('prod-A', 5);
  });
});