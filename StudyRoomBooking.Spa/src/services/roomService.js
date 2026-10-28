import { apiRequest } from './apiClient.js'

// All calls to the API that have to do with rooms
export function getRooms() {
  return apiRequest('/api/rooms')
}