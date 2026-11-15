import { apiRequest } from './apiClient.js'

// All calls to the API that have to do with bookings
export function getBookings() {
  return apiRequest('/api/bookings')
}

export function getBookingById(id) {
  return apiRequest(`/api/bookings/${id}`)
}