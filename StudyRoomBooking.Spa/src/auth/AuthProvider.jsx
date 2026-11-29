import { useState } from 'react'
import { jwtDecode } from 'jwt-decode'
import { AuthContext } from './authContext.js'
import { TOKEN_KEY } from '../services/apiClient.js'
import * as authService from '../services/authService.js'

// Where .NET puts the user id and user name in the token. The API builds the token
// with new JwtSecurityToken(claims: ...), which keeps the full ClaimTypes names.
// The short names are kept as a fallback, in case the API changes how it builds the token.
const ID_CLAIMS = ['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier', 'nameid', 'sub']
const NAME_CLAIMS = [
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name',
  'unique_name',
  'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress',
  'email',
]

// Where .NET puts the roles. One role is a string, several roles are an array.
const ROLE_CLAIMS = ['http://schemas.microsoft.com/ws/2008/06/identity/claims/role', 'role']

function rolesFrom(decoded) {
  const value = ROLE_CLAIMS.map((name) => decoded[name]).find((v) => v !== undefined)
  if (Array.isArray(value)) return value
  return typeof value === 'string' ? [value] : []
}

function firstClaim(decoded, names) {
  return names.map((name) => decoded[name]).find((value) => typeof value === 'string' && value !== '')
}

// Reads the user from a token, or returns null if it is missing, expired or has no user in it
function userFromToken(token) {
  if (!token) {
    return null
  }
  try {
    const decoded = jwtDecode(token)
    if (decoded.exp * 1000 <= Date.now()) {
      return null
    }
    const id = firstClaim(decoded, ID_CLAIMS)
    const name = firstClaim(decoded, NAME_CLAIMS)
    // isAdmin only decides what is shown. The API checks the role again.
    return id && name ? { id, name, isAdmin: rolesFrom(decoded).includes('Admin') } : null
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
