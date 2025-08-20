import React, { useState, useEffect } from 'react';
import { RdpConnection } from '../types/RdpConnection';
import { rdpConnectionsService } from '../services/rdpConnectionsService';
import './ConnectionList.css';

interface ConnectionListProps {
  onSelectConnection: (connection: RdpConnection) => void;
  onEditConnection: (connection: RdpConnection) => void;
  refreshTrigger: number;
}

const ConnectionList: React.FC<ConnectionListProps> = ({ 
  onSelectConnection, 
  onEditConnection, 
  refreshTrigger 
}) => {
  const [connections, setConnections] = useState<RdpConnection[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [connectingIds, setConnectingIds] = useState<Set<number>>(new Set());
  const [testingIds, setTestingIds] = useState<Set<number>>(new Set());

  useEffect(() => {
    loadConnections();
  }, [refreshTrigger]);

  const loadConnections = async () => {
    try {
      setLoading(true);
      const data = await rdpConnectionsService.getConnections();
      setConnections(data);
      setError(null);
    } catch (err) {
      setError('Erro ao carregar conexões');
      console.error('Erro ao carregar conexões:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleConnect = async (connection: RdpConnection) => {
    setConnectingIds(prev => new Set(prev).add(connection.id));
    try {
      // Primeiro, tentar abrir usando protocol handler (rdp://)
      try {
        const urlResult = await rdpConnectionsService.getRdpUrl(connection.id);
        window.location.href = urlResult.rdpUrl;
        
        // Mostrar mensagem de sucesso
        setTimeout(() => {
          alert(`✅ Abrindo conexão RDP...\n\nServidor: ${urlResult.serverAddress}:${urlResult.port}\nUsuário: ${urlResult.username}\n\n💡 Se não abriu automaticamente, verifique se o RDP está habilitado no Windows.`);
        }, 500);
        
      } catch (urlError) {
        console.warn('Protocol handler falhou, tentando método tradicional...', urlError);
        
        // Fallback: usar método tradicional (backend abre o processo)
        const result = await rdpConnectionsService.connectToRdp(connection.id);
        alert(`✅ ${result.message}\nServidor: ${result.connection.serverAddress}:${result.connection.port}\nProcesso ID: ${result.processId}`);
      }
      
    } catch (err: any) {
      const errorMessage = err.response?.data?.message || err.message || 'Erro desconhecido';
      const errorDetails = err.response?.data?.details ? `\nDetalhes: ${err.response.data.details}` : '';
      alert(`❌ Erro ao conectar ao servidor RDP\n${errorMessage}${errorDetails}`);
      console.error('Erro ao conectar:', err);
    } finally {
      setConnectingIds(prev => {
        const newSet = new Set(prev);
        newSet.delete(connection.id);
        return newSet;
      });
    }
  };

  const handleConnectBrowser = async (connection: RdpConnection) => {
    try {
      // Baixar arquivo RDP e abrir automaticamente
      const blob = await rdpConnectionsService.downloadRdpFile(connection.id);
      const url = window.URL.createObjectURL(blob);
      
      // Criar link temporário para download
      const link = document.createElement('a');
      link.href = url;
      link.download = `${connection.name.replace(/[^a-zA-Z0-9]/g, '_')}.rdp`;
      
      // Adicionar ao DOM, clicar e remover
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      
      // Limpiar URL do objeto
      setTimeout(() => window.URL.revokeObjectURL(url), 100);
      
      alert(`🌐 Arquivo RDP baixado!\n\nServidor: ${connection.serverAddress}:${connection.port}\nUsuário: ${connection.username}\n\n💡 Clique duas vezes no arquivo baixado para abrir a conexão RDP.`);
      
    } catch (err: any) {
      const errorMessage = err.response?.data?.message || err.message || 'Erro desconhecido';
      alert(`❌ Erro ao baixar arquivo RDP\n${errorMessage}\n\n💡 Use o botão Desktop como alternativa.`);
      console.error('Erro ao conectar:', err);
    }
  };

  const handleTestConnection = async (connection: RdpConnection) => {
    setTestingIds(prev => new Set(prev).add(connection.id));
    try {
      const result = await rdpConnectionsService.testConnection(connection.id);
      const icon = result.isReachable ? '✅' : '❌';
      const status = result.isReachable ? 'ACESSÍVEL' : 'INACESSÍVEL';
      alert(`${icon} TESTE DE CONEXÃO\n\nServidor: ${result.serverAddress}:${result.port}\nStatus: ${status}\n\n${result.message}`);
    } catch (err: any) {
      const errorMessage = err.response?.data?.message || err.message || 'Erro desconhecido';
      alert(`❌ Erro ao testar conexão\n${errorMessage}`);
      console.error('Erro ao testar:', err);
    } finally {
      setTestingIds(prev => {
        const newSet = new Set(prev);
        newSet.delete(connection.id);
        return newSet;
      });
    }
  };

  const handleDownloadRdp = async (connection: RdpConnection) => {
    try {
      const blob = await rdpConnectionsService.downloadRdpFile(connection.id);
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = `${connection.name.replace(/[^a-zA-Z0-9]/g, '_')}.rdp`;
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      window.URL.revokeObjectURL(url);
      alert(`📁 Arquivo RDP baixado: ${connection.name}.rdp`);
    } catch (err: any) {
      const errorMessage = err.response?.data?.message || err.message || 'Erro desconhecido';
      alert(`❌ Erro ao baixar arquivo RDP\n${errorMessage}`);
      console.error('Erro ao baixar RDP:', err);
    }
  };

  const handleDelete = async (connection: RdpConnection) => {
    if (window.confirm(`Tem certeza que deseja excluir a conexão "${connection.name}"?`)) {
      try {
        await rdpConnectionsService.deleteConnection(connection.id);
        loadConnections();
      } catch (err) {
        alert('Erro ao excluir conexão');
        console.error('Erro ao excluir:', err);
      }
    }
  };

  if (loading) return <div className="loading">Carregando conexões...</div>;
  if (error) return <div className="error">{error}</div>;

  return (
    <div className="connection-list">
      <h2>Conexões RDP</h2>
      {connections.length === 0 ? (
        <p className="no-connections">Nenhuma conexão encontrada.</p>
      ) : (
        <div className="connections-grid">
          {connections.map((connection) => (
            <div key={connection.id} className="connection-card">
              <div className="connection-header">
                <h3>{connection.name}</h3>
                <div className="connection-actions">
                  <button
                    className="btn btn-primary"
                    onClick={() => handleConnect(connection)}
                    disabled={connectingIds.has(connection.id)}
                    title="Conectar via protocol handler (recomendado)"
                  >
                    {connectingIds.has(connection.id) ? '🔄 Conectando...' : '� Conectar'}
                  </button>
                  <button
                    className="btn btn-primary-alt"
                    onClick={() => handleConnectBrowser(connection)}
                    title="Baixar e abrir arquivo RDP"
                  >
                    📥 Download
                  </button>
                  <button
                    className="btn btn-success"
                    onClick={() => handleTestConnection(connection)}
                    disabled={testingIds.has(connection.id)}
                    title="Testar conectividade"
                  >
                    {testingIds.has(connection.id) ? '🔄 Testando...' : '🔍 Testar'}
                  </button>
                  <button
                    className="btn btn-info"
                    onClick={() => handleDownloadRdp(connection)}
                    title="Baixar arquivo .rdp"
                  >
                    📁 RDP
                  </button>
                  <button
                    className="btn btn-secondary"
                    onClick={() => onEditConnection(connection)}
                    title="Editar conexão"
                  >
                    ✏️ Editar
                  </button>
                  <button
                    className="btn btn-danger"
                    onClick={() => handleDelete(connection)}
                    title="Excluir conexão"
                  >
                    🗑️ Excluir
                  </button>
                </div>
              </div>
              <div className="connection-details">
                <p><strong>Servidor:</strong> {connection.serverAddress}:{connection.port}</p>
                <p><strong>Usuário:</strong> {connection.username}</p>
                <p><strong>Senha:</strong> {connection.hasPassword ? '🔒 Configurada' : '❌ Não configurada'}</p>
                {connection.description && (
                  <p><strong>Descrição:</strong> {connection.description}</p>
                )}
                <p><strong>Criado em:</strong> {new Date(connection.createdAt).toLocaleDateString('pt-BR')}</p>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};

export default ConnectionList;
