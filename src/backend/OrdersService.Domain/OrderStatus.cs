namespace OrdersService.Domain;

public enum OrderStatus
{
    Created,
    PaymentProcessing,
    PaymentCompleted,
    PaymentFailed,
    Cancelled
}