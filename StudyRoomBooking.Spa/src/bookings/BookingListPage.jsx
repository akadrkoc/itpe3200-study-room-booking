import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { Alert, Button, Col, Form, ListGroup, Row } from 'react-bootstrap'
import { getBookings } from '../services/bookingService.js'
import { formatDateTime, formatTime } from '../shared/formatDate.js'
import { filterBookings, resultText } from '../shared/search.js'
import LoadingMessage from '../shared/LoadingMessage.jsx'

const emptySearch = { subject: '', from: '', to: '' }

// Same layout as Bookings/Index in Subapp 1
function BookingListPage() {
  const [search, setSearch] = useState(emptySearch)

  const { data: bookings, isPending, isError } = useQuery({
    queryKey: ['bookings'],
    queryFn: getBookings,
  })

  const shownBookings = bookings ? filterBookings(bookings, search) : []
  const datesInWrongOrder = search.from !== '' && search.to !== '' && search.from > search.to

  return (
    <>
      <div className="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-2">
        <h1 className="mb-0">Bookings</h1>
        <Link className="btn btn-primary" to="/bookings/new">New booking</Link>
      </div>
      <p className="text-muted">Upcoming study sessions, sorted by start time.</p>

      {/* Same search fields as Bookings/Index in Subapp 1. The list updates while typing. */}
      <Form className="mb-3" role="search" aria-label="Booking search" onSubmit={(e) => e.preventDefault()}>
        <Row className="g-3 align-items-end">
          <Col md={4}>
            <Form.Group controlId="bookingSearchSubject">
              <Form.Label>Search by subject</Form.Label>
              <Form.Control
                type="search"
                placeholder="For example ITPE3200"
                value={search.subject}
                onChange={(e) => setSearch({ ...search, subject: e.target.value })}
              />
            </Form.Group>
          </Col>
          <Col sm={6} md={3}>
            <Form.Group controlId="bookingSearchFrom">
              <Form.Label>From date</Form.Label>
              <Form.Control
                type="date"
                value={search.from}
                onChange={(e) => setSearch({ ...search, from: e.target.value })}
              />
            </Form.Group>
          </Col>
          <Col sm={6} md={3}>
            <Form.Group controlId="bookingSearchTo">
              <Form.Label>To date</Form.Label>
              <Form.Control
                type="date"
                value={search.to}
                onChange={(e) => setSearch({ ...search, to: e.target.value })}
              />
            </Form.Group>
          </Col>
          <Col md={2}>
            <Button variant="outline-secondary" onClick={() => setSearch(emptySearch)}>
              Clear search
            </Button>
          </Col>
        </Row>
      </Form>

      {/* Always on the page, so screen readers read the result when it changes (UX-10) */}
      <p role="status" className="text-muted">
        {datesInWrongOrder && 'The from date is after the to date. '}
        {bookings ? resultText(shownBookings.length, bookings.length, 'bookings') : ''}
      </p>

      {isPending && <LoadingMessage text="Loading bookings…" />}

      {isError && (
        <Alert variant="danger" role="alert">
          The bookings could not be loaded. Please try again later.
        </Alert>
      )}

      {bookings && bookings.length === 0 && (
        <Alert variant="info">There are no upcoming bookings.</Alert>
      )}

      {shownBookings.length > 0 && (
        <ListGroup>
          {shownBookings.map((booking) => (
            // Each row is one link, so its accessible name is the whole booking text
            <ListGroup.Item key={booking.id} action as={Link} to={`/bookings/${booking.id}`}>
              <div className="d-flex justify-content-between flex-wrap gap-2">
                <span className="fw-semibold">{booking.subject}</span>
                <span className="text-muted small">
                  <time dateTime={booking.startTime}>{formatDateTime(booking.startTime)}</time>
                  {' – '}
                  {formatTime(booking.endTime)}
                </span>
              </div>
              <div>{booking.topic}</div>
              <div className="text-muted small">{booking.roomName}</div>
            </ListGroup.Item>
          ))}
        </ListGroup>
      )}
    </>
  )
}

export default BookingListPage