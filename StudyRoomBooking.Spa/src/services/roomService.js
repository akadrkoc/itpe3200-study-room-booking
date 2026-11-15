import { apiRequest } from './apiClient.js'

// All calls to the API that have to do with rooms
export function getRooms() {
  return apiRequest('/api/rooms')
}
export function getRoomById(id) {
  return apiRequest(`/api/rooms/${id}`)
}