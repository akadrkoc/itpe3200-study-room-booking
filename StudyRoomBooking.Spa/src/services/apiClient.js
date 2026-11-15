// Shared code for all calls to the API.
// The services for each entity (rooms, bookings, messages) use this.

const API_URL = import.meta.env.VITE_API_URL

export async function apiRequest(path, options = {}) {
  const response = await fetch(`${API_URL}${path}`, {
    headers: { 'Content-Type': 'application/json' },
    ...options,
  })

  // The status is kept, so a page can tell "not found" apart from other errors
  if (!response.ok) {
    const error = new Error(`Request failed (status ${response.status})`)
    error.status = response.status
    throw error
  }

  // 204 No Content has no body to read, for example after a delete
  if (response.status === 204) {
    return null
  }

  return response.json()
}