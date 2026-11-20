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
