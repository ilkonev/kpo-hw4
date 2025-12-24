import React, { useState, useEffect } from 'react';
import { accountApi, AccountResponse } from '../api';

const AccountManager: React.FC = () => {
  const [balance, setBalance] = useState<number | null>(null);
  const [depositAmount, setDepositAmount] = useState<string>('');
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState<string>('');

  const loadBalance = async () => {
    try {
      const response = await accountApi.getBalance();
      setBalance(response.data.balance);
      setMessage('');
    } catch (error: any) {
      if (error.response?.status === 404) {
        setBalance(null);
        setMessage('Аккаунт не найден. Создайте счет сначала.');
      } else {
        setMessage('Ошибка при загрузке баланса');
      }
    }
  };

  const createAccount = async () => {
    setLoading(true);
    try {
      await accountApi.createAccount();
      setMessage('Счет создан успешно');
      loadBalance();
    } catch (error: any) {
      if (error.response?.status === 409) {
        setMessage('Аккаунт уже существует');
        loadBalance();
      } else {
        setMessage(error.response?.data || 'Ошибка при создании счета');
      }
    } finally {
      setLoading(false);
    }
  };

  const deposit = async () => {
    const amount = parseFloat(depositAmount);
    if (isNaN(amount) || amount <= 0) {
      setMessage('Введите корректную сумму');
      return;
    }

    setLoading(true);
    try {
      await accountApi.deposit(amount);
      setMessage(`Баланс пополнен на ${amount}`);
      setDepositAmount('');
      loadBalance();
    } catch (error: any) {
      setMessage(error.response?.data || 'Ошибка при пополнении баланса');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div style={{ border: '1px solid #ccc', padding: '20px', margin: '10px' }}>
      <h3>Управление счетом</h3>

      <div>
        <button onClick={createAccount} disabled={loading}>
          Создать счет
        </button>
      </div>

      <div style={{ marginTop: '10px' }}>
        <p>Текущий баланс: {balance !== null ? `${balance} руб.` : 'Аккаунт не создан'}</p>
        <button onClick={loadBalance}>Обновить баланс</button>
      </div>

      <div style={{ marginTop: '10px' }}>
        <input
          type="number"
          value={depositAmount}
          onChange={(e) => setDepositAmount(e.target.value)}
          placeholder="Сумма пополнения"
          style={{ marginRight: '10px' }}
        />
        <button onClick={deposit} disabled={loading}>
          Пополнить баланс
        </button>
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

export default AccountManager;
