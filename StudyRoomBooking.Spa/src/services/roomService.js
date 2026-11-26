import { apiRequest } from './apiClient.js'

// All calls to the API that have to do with rooms
export function getRooms() {
  return apiRequest('/api/rooms')
}
export function getRoomById(id) {
  return apiRequest(`/api/rooms/${id}`)
}
export function createRoom(data) {
  return apiRequest('/api/rooms', {
    method: 'POST',
    body: JSON.stringify(data),
  })
}

export function updateRoom(id, data) {
  return apiRequest(`/api/rooms/${id}`, {
    method: 'PUT',
    body: JSON.stringify(data),
  })
}

export function deleteRoom(id) {
  return apiRequest(`/api/rooms/${id}`, {
    method: 'DELETE',
  })
}