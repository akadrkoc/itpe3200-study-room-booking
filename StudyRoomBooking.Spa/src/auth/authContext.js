import { createContext } from 'react'

// Shared by AuthProvider and useAuth.
// In its own file, so ESLint's fast refresh rule gives no warning.
export const AuthContext = createContext(null)
