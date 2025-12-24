import React from 'react';
import AccountManager from './components/AccountManager';
import OrderManager from './components/OrderManager';
import './App.css';

function App() {
  return (
    <div className="App">
      <header style={{
        backgroundColor: '#282c34',
        padding: '20px',
        color: 'white',
        textAlign: 'center'
      }}>
        <h1>Интернет-магазин «Гоzон»</h1>
      </header>

      <main style={{ padding: '20px', maxWidth: '1200px', margin: '0 auto' }}>
        <div style={{ display: 'flex', gap: '20px', flexWrap: 'wrap' }}>
          <div style={{ flex: '1', minWidth: '400px' }}>
            <AccountManager />
          </div>
          <div style={{ flex: '1', minWidth: '400px' }}>
            <OrderManager />
          </div>
        </div>

      </main>
    </div>
  );
}

export default App;
