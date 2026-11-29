import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { Alert } from 'react-bootstrap'
import { useAuth } from './useAuth.js'

// Pages inside this route need a logged-in user, like [Authorize] in Subapp 1.
// Admin pages also require the Admin role.
// Others are sent to the login page, and back here afterwards.
function ProtectedRoute({ requireAdmin = false }) {
  const { user } = useAuth()
  const location = useLocation()

  if (!user) {
    return <Navigate to="/login" replace state={{ from: location.pathname + location.search }} />
  }

  // Same message as the Access denied page in Subapp 1
  if (requireAdmin && !user.isAdmin) {
    return (
      <Alert variant="warning" className="mt-4" role="alert">
        <h1 className="h4">Access denied</h1>
        <p className="mb-0">Only admins can manage rooms.</p>
      </Alert>
    )
  }

  return <Outlet />
}

export default ProtectedRoute