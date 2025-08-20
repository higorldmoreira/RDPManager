import axios from 'axios';
import { RdpConnection, CreateRdpConnectionDto, UpdateRdpConnectionDto } from '../types/RdpConnection';

const API_BASE_URL = 'http://localhost:5204/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

export const rdpConnectionsService = {
  // Buscar todas as conexões
  getConnections: async (): Promise<RdpConnection[]> => {
    const response = await api.get<RdpConnection[]>('/rdpconnections');
    return response.data;
  },

  // Buscar uma conexão específica
  getConnection: async (id: number): Promise<RdpConnection> => {
    const response = await api.get<RdpConnection>(`/rdpconnections/${id}`);
    return response.data;
  },

  // Criar nova conexão
  createConnection: async (dto: CreateRdpConnectionDto): Promise<RdpConnection> => {
    const response = await api.post<RdpConnection>('/rdpconnections', dto);
    return response.data;
  },

  // Atualizar conexão
  updateConnection: async (id: number, dto: UpdateRdpConnectionDto): Promise<void> => {
    await api.put(`/rdpconnections/${id}`, dto);
  },

  // Deletar conexão
  deleteConnection: async (id: number): Promise<void> => {
    await api.delete(`/rdpconnections/${id}`);
  },

  // Conectar ao RDP
  connectToRdp: async (id: number): Promise<any> => {
    const response = await api.post(`/rdpconnections/${id}/connect`);
    return response.data;
  },

  // Obter URL RDP para abertura direta no navegador
  getRdpUrl: async (id: number): Promise<any> => {
    const response = await api.get(`/rdpconnections/${id}/rdp-url`);
    return response.data;
  },

  // Testar conexão
  testConnection: async (id: number): Promise<any> => {
    const response = await api.post(`/rdpconnections/${id}/test`);
    return response.data;
  },

  // Baixar arquivo RDP
  downloadRdpFile: async (id: number): Promise<Blob> => {
    const response = await api.get(`/rdpconnections/${id}/rdp-file`, {
      responseType: 'blob'
    });
    return response.data;
  },

  // Buscar senha descriptografada
  getPassword: async (id: number): Promise<{ password: string }> => {
    const response = await api.get<{ password: string }>(`/rdpconnections/${id}/password`);
    return response.data;
  },
};
