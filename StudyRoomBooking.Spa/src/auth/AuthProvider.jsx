import { useState } from 'react'
import { jwtDecode } from 'jwt-decode'
import { AuthContext } from './authContext.js'
import { TOKEN_KEY } from '../services/apiClient.js'
import * as authService from '../services/authService.js'

// Reads the user from a token, or returns null if it is missing or expired.
// "nameid" and "unique_name" are the names .NET gives the user id and user name in the token.
function userFromToken(token) {
  if (!token) {
    return null
  }
  try {
    const decoded = jwtDecode(token)
    if (decoded.exp * 1000 <= Date.now()) {
      return null
    }
    return { id: decoded.nameid, name: decoded.unique_name ?? decoded.email }
  } catch {
    return null
  }
}

// Used once when the app starts, so a page reload keeps the user logged in
function readStoredUser() {
  const user = userFromToken(localStorage.getItem(TOKEN_KEY))
  if (!user) {
    localStorage.removeItem(TOKEN_KEY)
  }
  return user
}

// Keeps track of who is logged in, for the whole app.
// Same role as the login cookie in Subapp 1.
function AuthProvider({ children }) {
  const [user, setUser] = useState(readStoredUser)

  async function login(email, password) {
    const { token } = await authService.login(email, password)
    localStorage.setItem(TOKEN_KEY, token)
    setUser(userFromToken(token))
  }

  async function register(email, password) {
    await authService.register(email, password)
    // The API only returns a token when logging in, so we log in right after
    await login(email, password)
  }

  function logout() {
    localStorage.removeItem(TOKEN_KEY)
    setUser(null)
  }

  return (
    <AuthContext.Provider value={{ user, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  )
}

export default AuthProvider
