import React, { useState } from 'react';
import ConnectionList from './components/ConnectionList';
import ConnectionForm from './components/ConnectionForm';
import { RdpConnection } from './types/RdpConnection';
import './App.css';

function App() {
  const [showForm, setShowForm] = useState(false);
  const [editingConnection, setEditingConnection] = useState<RdpConnection | null>(null);
  const [refreshTrigger, setRefreshTrigger] = useState(0);

  const handleNewConnection = () => {
    setEditingConnection(null);
    setShowForm(true);
  };

  const handleEditConnection = (connection: RdpConnection) => {
    setEditingConnection(connection);
    setShowForm(true);
  };

  const handleFormSuccess = () => {
    setShowForm(false);
    setEditingConnection(null);
    setRefreshTrigger(prev => prev + 1);
  };

  const handleFormCancel = () => {
    setShowForm(false);
    setEditingConnection(null);
  };

  return (
    <div className="App">
      <header className="App-header">
        <h1>RDP Manager</h1>
        <button 
          className="btn btn-primary"
          onClick={handleNewConnection}
        >
          Nova Conexão
        </button>
      </header>
      
      <main>
        <ConnectionList 
          onSelectConnection={() => {}}
          onEditConnection={handleEditConnection}
          refreshTrigger={refreshTrigger}
        />
      </main>

      {showForm && (
        <ConnectionForm
          connection={editingConnection}
          onSuccess={handleFormSuccess}
          onCancel={handleFormCancel}
        />
      )}
    </div>
  );
}

export default App;
