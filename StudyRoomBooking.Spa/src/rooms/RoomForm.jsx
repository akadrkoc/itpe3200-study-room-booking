import { useState } from 'react'
import { Alert, Button, Form } from 'react-bootstrap'
import { Link } from 'react-router-dom'

function RoomForm({
  initialValues,
  submitLabel,
  submitting,
  serverErrors,
  cancelTo,
  onSubmit,
}) {
  const [name, setName] = useState(initialValues.name ?? '')
  const [location, setLocation] = useState(initialValues.location ?? '')
  const [capacity, setCapacity] = useState(
    initialValues.capacity?.toString() ?? ''
  )

  function handleSubmit(event) {
    event.preventDefault()

    onSubmit({
      name: name.trim(),
      location: location.trim(),
      capacity: Number(capacity),
    })
  }

  return (
    <Form onSubmit={handleSubmit}>
      {serverErrors?.length > 0 && (
        <Alert variant="danger" role="alert">
          <ul className="mb-0">
            {serverErrors.map((message, index) => (
              <li key={index}>{message}</li>
            ))}
          </ul>
        </Alert>
      )}

      <Form.Group className="mb-3" controlId="roomName">
        <Form.Label>Room name</Form.Label>
        <Form.Control
          required
          maxLength={50}
          value={name}
          onChange={(event) => setName(event.target.value)}
        />
      </Form.Group>

      <Form.Group className="mb-3" controlId="roomLocation">
        <Form.Label>Location</Form.Label>
        <Form.Control
          required
          maxLength={100}
          value={location}
          onChange={(event) => setLocation(event.target.value)}
        />
      </Form.Group>

      <Form.Group className="mb-3" controlId="roomCapacity">
        <Form.Label>Capacity</Form.Label>
        <Form.Control
          type="number"
          required
          min={1}
          max={50}
          value={capacity}
          onChange={(event) => setCapacity(event.target.value)}
        />
      </Form.Group>

      <div className="d-flex gap-2">
        <Button type="submit" disabled={submitting}>
          {submitting ? 'Saving…' : submitLabel}
        </Button>

        <Button as={Link} to={cancelTo} variant="outline-secondary">
          Cancel
        </Button>
      </div>
    </Form>
  )
}

export default RoomForm