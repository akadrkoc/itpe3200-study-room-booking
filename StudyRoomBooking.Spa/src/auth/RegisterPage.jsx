import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { Alert, Button, Form } from 'react-bootstrap'
import { useAuth } from './useAuth.js'
import { getErrorMessages } from '../shared/errorMessages.js'

function RegisterPage() {
  const { register } = useAuth()
  const navigate = useNavigate()

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [errors, setErrors] = useState([])
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(event) {
    event.preventDefault()

    // Same check as RegisterViewModel in Subapp 1
    if (password !== confirmPassword) {
      setErrors(['The passwords do not match.'])
      return
    }

    setErrors([])
    setSubmitting(true)
    try {
      await register(email, password)
      navigate('/rooms', { replace: true })
    } catch (err) {
      // Identity sends a list of what is wrong with the email or password
      setErrors(getErrorMessages(err, 'Could not register. Please try again later.'))
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <>
      <h1>Register</h1>

      <Form onSubmit={handleSubmit} style={{ maxWidth: '25rem' }}>
        {errors.length > 0 && (
          <Alert variant="danger" role="alert">
            <ul className="mb-0">
              {errors.map((message) => <li key={message}>{message}</li>)}
            </ul>
          </Alert>
        )}

        <Form.Group className="mb-3" controlId="registerEmail">
          <Form.Label>Email</Form.Label>
          <Form.Control
            type="email"
            autoComplete="username"
            required
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
        </Form.Group>

        <Form.Group className="mb-3" controlId="registerPassword">
          <Form.Label>Password</Form.Label>
          <Form.Control
            type="password"
            autoComplete="new-password"
            required
            aria-describedby="passwordHelp"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
          <Form.Text id="passwordHelp">
            At least 6 characters, with an uppercase letter, a lowercase letter, a number and a symbol.
          </Form.Text>
        </Form.Group>

        <Form.Group className="mb-3" controlId="registerConfirmPassword">
          <Form.Label>Confirm password</Form.Label>
          <Form.Control
            type="password"
            autoComplete="new-password"
            required
            value={confirmPassword}
            onChange={(e) => setConfirmPassword(e.target.value)}
          />
        </Form.Group>

        <Button type="submit" disabled={submitting}>
          {submitting ? 'Registering…' : 'Register'}
        </Button>
      </Form>

      <p className="mt-3">Already have an account? <Link to="/login">Log in</Link></p>
    </>
  )
}

export default RegisterPage
