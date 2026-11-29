import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { Alert, Button, Card, Col, Form, Row } from 'react-bootstrap'
import { getRooms } from '../services/roomService.js'
import { filterRooms, resultText } from '../shared/search.js'
import LoadingMessage from '../shared/LoadingMessage.jsx'
import { useAuth } from '../auth/useAuth.js'

const emptySearch = { text: '', minCapacity: '' }

function RoomListPage() {
  const [search, setSearch] = useState(emptySearch)
  const { user } = useAuth()

  const { data: rooms, isPending, isError } = useQuery({
    queryKey: ['rooms'],
    queryFn: getRooms,
  })

  const shownRooms = rooms ? filterRooms(rooms, search) : []

  return (
    <>
      <h1>Study Rooms</h1>

      {user?.isAdmin && (
        <div className="mb-3">
          <Link className="btn btn-primary" to="/rooms/new">
            Add a new room
          </Link>
        </div>
      )}

      {/* Same search fields as Rooms/Index in Subapp 1. The list updates while typing. */}
      <Form className="mb-3" role="search" aria-label="Room search" onSubmit={(e) => e.preventDefault()}>
        <Row className="g-3 align-items-end">
          <Col md={6}>
            <Form.Group controlId="roomSearch">
              <Form.Label>Search rooms</Form.Label>
              <Form.Control
                type="search"
                placeholder="Room name or location"
                value={search.text}
                onChange={(e) => setSearch({ ...search, text: e.target.value })}
              />
            </Form.Group>
          </Col>
          <Col sm={6} md={3}>
            <Form.Group controlId="roomMinCapacity">
              <Form.Label>Minimum capacity</Form.Label>
              <Form.Control
                type="number"
                min={1}
                value={search.minCapacity}
                onChange={(e) => setSearch({ ...search, minCapacity: e.target.value })}
              />
            </Form.Group>
          </Col>
          <Col sm={6} md={3}>
            <Button variant="outline-secondary" onClick={() => setSearch(emptySearch)}>
              Clear search
            </Button>
          </Col>
        </Row>
      </Form>

      {/* Always on the page, so screen readers read the result when it changes (UX-10) */}
      <p role="status" className="text-muted">
        {rooms ? resultText(shownRooms.length, rooms.length, 'rooms') : ''}
      </p>

      {isPending && <LoadingMessage text="Loading rooms…" />}

      {isError && (
        <Alert variant="danger" role="alert">
          The rooms could not be loaded. Please try again later.
        </Alert>
      )}

      {rooms && rooms.length === 0 && (
        <Alert variant="info">No study rooms have been registered yet.</Alert>
      )}

      {shownRooms.length > 0 && (
        <Row xs={1} md={2} lg={3} className="g-3">
          {shownRooms.map((room) => (
            <Col key={room.id}>
              <Card className="h-100">
                <Card.Body className="d-flex flex-column">
                  <Card.Title as="h2" className="h5">{room.name}</Card.Title>
                  <Card.Text className="mb-1">{room.location}</Card.Text>
                  <Card.Text className="text-muted">Seats {room.capacity}</Card.Text>
                  <Link className="btn btn-primary mt-auto align-self-start" to={`/rooms/${room.id}`}>
                    View details<span className="visually-hidden"> for {room.name}</span>
                  </Link>
                </Card.Body>
              </Card>
            </Col>
          ))}
        </Row>
      )}
    </>
  )
}

export default RoomListPage
