import axios from 'axios'

const api = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json',
  },
})

export interface Asset {
  id: number
  name: string
  serialNumber: string
  status: string
  locationId: number | null
  locationName: string | null
  assignedUserId: number | null
  assignedUserName: string | null
  description: string | null
  category: string | null
  createdAt: string
  updatedAt: string
}

export interface CreateAsset {
  name: string
  serialNumber: string
  status: string
  locationId: number | null
  assignedUserId: number | null
  description: string | null
  category: string | null
}

export interface Location {
  id: number
  name: string
  building: string | null
  room: string | null
  assetCount: number
}

export interface CreateLocation {
  name: string
  building: string | null
  room: string | null
}

export interface User {
  id: number
  username: string
  email: string
  fullName: string | null
  department: string | null
  createdAt: string
  assignedAssetCount: number
}

export interface StatusHistory {
  id: number
  assetId: number
  assetName: string
  oldStatus: string
  newStatus: string
  changedDate: string
  notes: string | null
  changedByUserId: number | null
  changedByUserName: string | null
}

export interface Dashboard {
  totalAssets: number
  operationalAssets: number
  underMaintenanceAssets: number
  decommissionedAssets: number
  assetsByCategory: { category: string; count: number }[]
  assetsByLocation: { location: string; count: number }[]
  recentActivities: { id: number; assetName: string; action: string; date: string }[]
}

export const assetsApi = {
  getAll: async (params?: { search?: string; status?: string; locationId?: number; category?: string }) => {
    const response = await api.get<Asset[]>('/assets', { params })
    return response.data
  },
  getById: async (id: number) => {
    const response = await api.get<Asset>(`/assets/${id}`)
    return response.data
  },
  getHistory: async (id: number) => {
    const response = await api.get<StatusHistory[]>(`/assets/${id}/history`)
    return response.data
  },
  create: async (data: CreateAsset) => {
    const response = await api.post<Asset>('/assets', data)
    return response.data
  },
  update: async (id: number, data: CreateAsset) => {
    const response = await api.put<Asset>(`/assets/${id}`, data)
    return response.data
  },
  delete: async (id: number) => {
    await api.delete(`/assets/${id}`)
  },
  getCategories: async () => {
    const response = await api.get<string[]>('/assets/categories')
    return response.data
  },
}

export const locationsApi = {
  getAll: async () => {
    const response = await api.get<Location[]>('/locations')
    return response.data
  },
  getById: async (id: number) => {
    const response = await api.get<Location>(`/locations/${id}`)
    return response.data
  },
  create: async (data: CreateLocation) => {
    const response = await api.post<Location>('/locations', data)
    return response.data
  },
  update: async (id: number, data: CreateLocation) => {
    const response = await api.put<Location>(`/locations/${id}`, data)
    return response.data
  },
  delete: async (id: number) => {
    await api.delete(`/locations/${id}`)
  },
}

export const usersApi = {
  getAll: async () => {
    const response = await api.get<User[]>('/users')
    return response.data
  },
  getById: async (id: number) => {
    const response = await api.get<User>(`/users/${id}`)
    return response.data
  },
}

export const dashboardApi = {
  get: async () => {
    const response = await api.get<Dashboard>('/dashboard')
    return response.data
  },
}

export default api
