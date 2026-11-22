// Shared code for all calls to the API.
// The services for each entity (rooms, bookings, messages) use this.

const API_URL = import.meta.env.VITE_API_URL

// Where the login token is stored in the browser
export const TOKEN_KEY = 'token'

export async function apiRequest(path, options = {}) {
  const headers = { 'Content-Type': 'application/json', ...options.headers }

  // Logged-in users send their token, so the API knows who they are
  const token = localStorage.getItem(TOKEN_KEY)
  if (token) {
    headers.Authorization = `Bearer ${token}`
  }

  const response = await fetch(`${API_URL}${path}`, { ...options, headers })

  // The status and the body are kept, so a page can show the right message
  if (!response.ok) {
    const error = new Error(`Request failed (status ${response.status})`)
    error.status = response.status
    error.body = await readBody(response)
    throw error
  }

  // 204 No Content has no body to read, for example after a delete
  if (response.status === 204) {
    return null
  }

  return response.json()
}

// The API answers errors with either JSON or plain text
async function readBody(response) {
  const text = await response.text()
  try {
    return JSON.parse(text)
  } catch {
    return text
  }
}
