import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { Alert, Card, Col, Row, Spinner } from 'react-bootstrap'
import { getRooms } from '../services/roomService.js'

function RoomListPage() {
  const { data: rooms, isPending, isError } = useQuery({
    queryKey: ['rooms'],
    queryFn: getRooms,
  })

  return (
    <>
      <h1>Study Rooms</h1>

      {isPending && (
        <div role="status" className="d-flex align-items-center gap-2">
          <Spinner animation="border" size="sm" aria-hidden="true" />
          <span>Loading rooms…</span>
        </div>
      )}

      {isError && (
        <Alert variant="danger" role="alert">
          The rooms could not be loaded. Please try again later.
        </Alert>
      )}

      {rooms && rooms.length === 0 && (
        <Alert variant="info">No study rooms have been registered yet.</Alert>
      )}

      {rooms && rooms.length > 0 && (
        <Row xs={1} md={2} lg={3} className="g-3">
          {rooms.map((room) => (
            <Col key={room.id}>
              <Card className="h-100">
                <Card.Body className="d-flex flex-column">
                  <Card.Title as="h2" className="h5">{room.name}</Card.Title>
                  <Card.Text className="mb-1">{room.location}</Card.Text>
                  <Card.Text className="text-muted">Seats {room.capacity}</Card.Text>
                  <Link className="btn btn-primary mt-auto align-self-start" to={`/rooms/${room.id}`}> 
                    View details <span className="visually-hidden"> for {room.name}</span></Link>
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