import React, { useState } from 'react';
import { CreateRdpConnectionDto, UpdateRdpConnectionDto, RdpConnection } from '../types/RdpConnection';
import { rdpConnectionsService } from '../services/rdpConnectionsService';
import './ConnectionForm.css';

interface ConnectionFormProps {
  connection?: RdpConnection | null;
  onSuccess: () => void;
  onCancel: () => void;
}

const ConnectionForm: React.FC<ConnectionFormProps> = ({ connection, onSuccess, onCancel }) => {
  const [formData, setFormData] = useState({
    name: connection?.name || '',
    serverAddress: connection?.serverAddress || '',
    port: connection?.port || 3389,
    username: connection?.username || '',
    password: '',
    description: connection?.description || '',
    isActive: connection?.isActive ?? true,
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);

    try {
      if (connection) {
        // Atualizar conexão existente
        const updateDto: UpdateRdpConnectionDto = {
          ...formData,
          password: formData.password || undefined,
        };
        await rdpConnectionsService.updateConnection(connection.id, updateDto);
      } else {
        // Criar nova conexão
        const createDto: CreateRdpConnectionDto = {
          name: formData.name,
          serverAddress: formData.serverAddress,
          port: formData.port,
          username: formData.username,
          password: formData.password || undefined,
          description: formData.description,
        };
        await rdpConnectionsService.createConnection(createDto);
      }
      onSuccess();
    } catch (err) {
      setError('Erro ao salvar conexão');
      console.error('Erro ao salvar:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    const { name, value, type } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: type === 'number' ? parseInt(value) || 0 : value,
    }));
  };

  const handleCheckboxChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, checked } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: checked,
    }));
  };

  return (
    <div className="connection-form-overlay">
      <div className="connection-form">
        <h2>{connection ? 'Editar Conexão' : 'Nova Conexão'}</h2>
        
        {error && <div className="error">{error}</div>}
        
        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label htmlFor="name">Nome da Conexão:</label>
            <input
              type="text"
              id="name"
              name="name"
              value={formData.name}
              onChange={handleChange}
              required
              maxLength={100}
            />
          </div>

          <div className="form-group">
            <label htmlFor="serverAddress">Endereço do Servidor:</label>
            <input
              type="text"
              id="serverAddress"
              name="serverAddress"
              value={formData.serverAddress}
              onChange={handleChange}
              required
              maxLength={255}
              placeholder="Ex: 192.168.1.100 ou servidor.empresa.com"
            />
          </div>

          <div className="form-group">
            <label htmlFor="port">Porta:</label>
            <input
              type="number"
              id="port"
              name="port"
              value={formData.port}
              onChange={handleChange}
              min={1}
              max={65535}
            />
          </div>

          <div className="form-group">
            <label htmlFor="username">Nome de Usuário:</label>
            <input
              type="text"
              id="username"
              name="username"
              value={formData.username}
              onChange={handleChange}
              maxLength={100}
            />
          </div>

          <div className="form-group">
            <label htmlFor="password">Senha:</label>
            <input
              type="password"
              id="password"
              name="password"
              value={formData.password}
              onChange={handleChange}
              placeholder={connection ? "Deixe em branco para manter a senha atual" : ""}
            />
            <small className="form-hint">
              {connection 
                ? "A senha é criptografada e armazenada com segurança. Deixe em branco para não alterar."
                : "A senha será criptografada e armazenada com segurança."
              }
            </small>
          </div>

          <div className="form-group">
            <label htmlFor="description">Descrição (opcional):</label>
            <textarea
              id="description"
              name="description"
              value={formData.description}
              onChange={handleChange}
              maxLength={255}
              rows={3}
            />
          </div>

          {connection && (
            <div className="form-group">
              <label className="checkbox-label">
                <input
                  type="checkbox"
                  name="isActive"
                  checked={formData.isActive}
                  onChange={handleCheckboxChange}
                />
                Conexão ativa
              </label>
            </div>
          )}

          <div className="form-actions">
            <button type="button" onClick={onCancel} className="btn btn-secondary">
              Cancelar
            </button>
            <button type="submit" disabled={loading} className="btn btn-primary">
              {loading ? 'Salvando...' : 'Salvar'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default ConnectionForm;
