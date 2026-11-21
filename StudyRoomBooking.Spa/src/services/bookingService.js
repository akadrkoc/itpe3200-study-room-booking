import { apiRequest } from './apiClient.js'

// All calls to the API that have to do with bookings
export function getBookings() {
  return apiRequest('/api/bookings')
}

export function getBookingById(id) {
  return apiRequest(`/api/bookings/${id}`)
}

// booking: { roomId, subject, topic, startTime, endTime }
export function createBooking(booking) {
  return apiRequest('/api/bookings', {
    method: 'POST',
    body: JSON.stringify(booking),
  })
}

export function updateBooking(id, booking) {
  return apiRequest(`/api/bookings/${id}`, {
    method: 'PUT',
    body: JSON.stringify(booking),
  })
}

export function deleteBooking(id) {
  return apiRequest(`/api/bookings/${id}`, { method: 'DELETE' })
}

// Names of everyone who has joined. Needs a logged-in user, since the names are email addresses.
export function getParticipants(id) {
  return apiRequest(`/api/bookings/${id}/participants`)
}

export function joinBooking(id) {
  return apiRequest(`/api/bookings/${id}/join`, { method: 'POST' })
}

export function leaveBooking(id) {
  return apiRequest(`/api/bookings/${id}/leave`, { method: 'POST' })
}
