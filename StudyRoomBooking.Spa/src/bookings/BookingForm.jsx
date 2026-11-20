import { useState } from 'react'
import { Link } from 'react-router-dom'
import { Alert, Button, Col, Form, Row } from 'react-bootstrap'

// Shared by the create and edit pages, same as _BookingForm in Subapp 1.
// The page decides what happens when the form is sent, through onSubmit.
function BookingForm({ initialValues, rooms, submitLabel, submitting, serverErrors, cancelTo, onSubmit }) {
  const [roomId, setRoomId] = useState(initialValues.roomId ?? '')
  const [subject, setSubject] = useState(initialValues.subject ?? '')
  const [topic, setTopic] = useState(initialValues.topic ?? '')
  const [startTime, setStartTime] = useState(initialValues.startTime)
  const [endTime, setEndTime] = useState(initialValues.endTime)
  const [formErrors, setFormErrors] = useState([])

  function handleSubmit(event) {
    event.preventDefault()

    // Same time rules as the API, checked here first so the user gets an answer at once.
    // Required fields and lengths are checked by the browser (required, maxLength).
    const errors = []
    if (new Date(startTime) <= new Date()) {
      errors.push('The start time must be in the future.')
    }
    if (new Date(endTime) <= new Date(startTime)) {
      errors.push('End time must be after start time.')
    }
    setFormErrors(errors)
    if (errors.length > 0) {
      return
    }

    onSubmit({
      roomId: Number(roomId),
      subject: subject.trim(),
      topic: topic.trim(),
      startTime,
      endTime,
    })
  }

  // Errors from this form come first, then errors from the API
  const errors = formErrors.length > 0 ? formErrors : serverErrors

  return (
    <Form onSubmit={handleSubmit} className="mt-3" style={{ maxWidth: '40rem' }}>
      {errors.length > 0 && (
        <Alert variant="danger" role="alert">
          <ul className="mb-0">
            {errors.map((message) => <li key={message}>{message}</li>)}
          </ul>
        </Alert>
      )}

      <Form.Group className="mb-3" controlId="bookingRoom">
        <Form.Label>Room</Form.Label>
        <Form.Select required value={roomId} onChange={(e) => setRoomId(e.target.value)}>
          <option value="">Choose a room</option>
          {rooms.map((room) => (
            <option key={room.id} value={room.id}>
              {room.name}, {room.location} ({room.capacity} seats)
            </option>
          ))}
        </Form.Select>
      </Form.Group>

      <Form.Group className="mb-3" controlId="bookingSubject">
        <Form.Label>Course code</Form.Label>
        <Form.Control
          required
          maxLength={20}
          placeholder="For example ITPE3200"
          value={subject}
          onChange={(e) => setSubject(e.target.value)}
        />
      </Form.Group>

      <Form.Group className="mb-3" controlId="bookingTopic">
        <Form.Label>Topic</Form.Label>
        <Form.Control
          required
          maxLength={100}
          value={topic}
          onChange={(e) => setTopic(e.target.value)}
        />
      </Form.Group>

      <Row>
        <Col sm={6}>
          <Form.Group className="mb-3" controlId="bookingStart">
            <Form.Label>Start time</Form.Label>
            <Form.Control
              type="datetime-local"
              required
              value={startTime}
              onChange={(e) => setStartTime(e.target.value)}
            />
          </Form.Group>
        </Col>
        <Col sm={6}>
          <Form.Group className="mb-3" controlId="bookingEnd">
            <Form.Label>End time</Form.Label>
            <Form.Control
              type="datetime-local"
              required
              value={endTime}
              onChange={(e) => setEndTime(e.target.value)}
            />
          </Form.Group>
        </Col>
      </Row>

      <Button type="submit" disabled={submitting}>
        {submitting ? 'Saving…' : submitLabel}
      </Button>
      <Link className="btn btn-link" to={cancelTo}>Cancel</Link>
    </Form>
  )
}

export default BookingForm
