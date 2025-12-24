import React, { useState, useEffect } from 'react';
import { orderApi, OrderDto } from '../api';

const OrderManager: React.FC = () => {
  const [orders, setOrders] = useState<OrderDto[]>([]);
  const [description, setDescription] = useState<string>('');
  const [amount, setAmount] = useState<string>('');
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState<string>('');

  const loadOrders = async () => {
    try {
      const response = await orderApi.getOrders();
      setOrders(response.data.orders);
    } catch (error) {
      setMessage('Ошибка при загрузке заказов');
    }
  };

  const createOrder = async () => {
    const orderAmount = parseFloat(amount);
    if (!description.trim()) {
      setMessage('Введите описание заказа');
      return;
    }
    if (isNaN(orderAmount) || orderAmount <= 0) {
      setMessage('Введите корректную сумму');
      return;
    }

    setLoading(true);
    try {
      await orderApi.createOrder(description, orderAmount);
      setMessage('Заказ создан успешно');
      setDescription('');
      setAmount('');
      loadOrders();
    } catch (error: any) {
      setMessage(error.response?.data || 'Ошибка при создании заказа');
    } finally {
      setLoading(false);
    }
  };

  const getStatusText = (status: number) => {
    switch (status) {
      case 0: return 'Создан';
      case 1: return 'Обработка платежа';
      case 2: return 'Оплачен';
      case 3: return 'Ошибка оплаты';
      case 4: return 'Отменен';
      default: return `Статус ${status}`;
    }
  };

  useEffect(() => {
    loadOrders();
  }, []);

  return (
    <div style={{ border: '1px solid #ccc', padding: '20px', margin: '10px' }}>
      <h3>Управление заказами</h3>

      <div style={{ marginBottom: '20px' }}>
        <input
          type="text"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          placeholder="Описание заказа"
          style={{ marginRight: '10px', width: '200px' }}
        />
        <input
          type="number"
          value={amount}
          onChange={(e) => setAmount(e.target.value)}
          placeholder="Сумма"
          style={{ marginRight: '10px' }}
        />
        <button onClick={createOrder} disabled={loading}>
          Создать заказ
        </button>
      </div>

      <div style={{ marginBottom: '10px' }}>
        <button onClick={loadOrders}>Обновить список заказов</button>
      </div>

      <div>
        <h4>Мои заказы:</h4>
        {orders.length === 0 ? (
          <p>Заказов пока нет</p>
        ) : (
          <ul style={{ listStyle: 'none', padding: 0 }}>
            {orders.map((order) => (
              <li key={order.id} style={{
                border: '1px solid #eee',
                padding: '10px',
                margin: '5px 0',
                borderRadius: '4px'
              }}>
                <div><strong>ID:</strong> {order.id}</div>
                <div><strong>Описание:</strong> {order.description}</div>
                <div><strong>Сумма:</strong> {order.amount} руб.</div>
                <div><strong>Статус:</strong> {getStatusText(order.status)}</div>
                <div><strong>Создан:</strong> {new Date(order.createdAt).toLocaleString()}</div>
                {order.updatedAt && (
                  <div><strong>Обновлен:</strong> {new Date(order.updatedAt).toLocaleString()}</div>
                )}
              </li>
            ))}
          </ul>
        )}
      </div>

      {message && (
        <div style={{
          marginTop: '10px',
          padding: '10px',
          backgroundColor: message.includes('Ошибка') ? '#ffebee' : '#e8f5e8',
          border: '1px solid #ccc'
        }}>
          {message}
        </div>
      )}
    </div>
  );
};

export default OrderManager;
