import { useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { Alert, Button, Form } from 'react-bootstrap'
import { useAuth } from './useAuth.js'

function LoginPage() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState(null)
  const [submitting, setSubmitting] = useState(false)

  // Where to go after logging in: the page that sent the user here, or the room list
  const from = location.state?.from ?? '/rooms'

  async function handleSubmit(event) {
    event.preventDefault()
    setError(null)
    setSubmitting(true)
    try {
      await login(email, password)
      navigate(from, { replace: true })
    } catch (err) {
      setError(err.status === 401
        ? 'Wrong email or password.'
        : 'Could not log in. Please try again later.')
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <>
      <h1>Log in</h1>

      <Form onSubmit={handleSubmit} style={{ maxWidth: '25rem' }}>
        {error && <Alert variant="danger" role="alert">{error}</Alert>}

        <Form.Group className="mb-3" controlId="loginEmail">
          <Form.Label>Email</Form.Label>
          <Form.Control
            type="email"
            autoComplete="username"
            required
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
        </Form.Group>

        <Form.Group className="mb-3" controlId="loginPassword">
          <Form.Label>Password</Form.Label>
          <Form.Control
            type="password"
            autoComplete="current-password"
            required
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
        </Form.Group>

        <Button type="submit" disabled={submitting}>
          {submitting ? 'Logging in…' : 'Log in'}
        </Button>
      </Form>

      <p className="mt-3">No account? <Link to="/register">Register</Link></p>
    </>
  )
}

export default LoginPage
