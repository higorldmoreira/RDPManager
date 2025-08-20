export interface RdpConnection {
  id: number;
  name: string;
  serverAddress: string;
  port: number;
  username: string;
  hasPassword: boolean;
  description?: string;
  createdAt: string;
  updatedAt: string;
  isActive: boolean;
}

export interface CreateRdpConnectionDto {
  name: string;
  serverAddress: string;
  port: number;
  username: string;
  password?: string;
  description?: string;
}

export interface UpdateRdpConnectionDto {
  name: string;
  serverAddress: string;
  port: number;
  username: string;
  password?: string;
  description?: string;
  isActive: boolean;
}
