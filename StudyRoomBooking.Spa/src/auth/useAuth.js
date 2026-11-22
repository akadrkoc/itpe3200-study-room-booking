import { useContext } from 'react'
import { AuthContext } from './authContext.js'

// Gives any component access to the logged-in user and the login functions
export function useAuth() {
  return useContext(AuthContext)
}
