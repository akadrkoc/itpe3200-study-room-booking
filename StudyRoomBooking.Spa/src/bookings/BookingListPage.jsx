import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { Alert, ListGroup, Spinner } from 'react-bootstrap'
import { getBookings } from '../services/bookingService.js'
import { formatDateTime, formatTime } from '../shared/formatDate.js'

// Same layout as Bookings/Index in Subapp 1
function BookingListPage() {
  const { data: bookings, isPending, isError } = useQuery({
    queryKey: ['bookings'],
    queryFn: getBookings,
  })

  return (
    <>
      <h1>Bookings</h1>

      {isPending && (
        <div role="status" className="d-flex align-items-center gap-2">
          <Spinner animation="border" size="sm" aria-hidden="true" />
          <span>Loading bookings…</span>
        </div>
      )}

      {isError && (
        <Alert variant="danger" role="alert">
          The bookings could not be loaded. Please try again later.
        </Alert>
      )}

      {bookings && bookings.length === 0 && (
        <Alert variant="info">There are no upcoming bookings.</Alert>
      )}

      {bookings && bookings.length > 0 && (
        <ListGroup>
          {bookings.map((booking) => (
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