import { apiRequest } from './apiClient.js'

// All calls to the API that have to do with messages in a session
export function getMessages(bookingId) {
  return apiRequest(`/api/bookings/${bookingId}/messages`)
}

export function createMessage(bookingId, content) {
  return apiRequest(`/api/bookings/${bookingId}/messages`, {
    method: 'POST',
    body: JSON.stringify({ content }),
  })
}

export function getMessageById(id) {
  return apiRequest(`/api/messages/${id}`)
}

export function updateMessage(id, content) {
  return apiRequest(`/api/messages/${id}`, {
    method: 'PUT',
    body: JSON.stringify({ content }),
  })
}

export function deleteMessage(id) {
  return apiRequest(`/api/messages/${id}`, { method: 'DELETE' })
}
