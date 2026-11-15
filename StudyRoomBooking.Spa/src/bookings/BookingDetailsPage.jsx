import { useQuery } from '@tanstack/react-query'
import { Link, useParams } from 'react-router-dom'
import { Alert, Spinner } from 'react-bootstrap'
import { getBookingById } from '../services/bookingService.js'
import { formatDateTime, formatTime } from '../shared/formatDate.js'

// Same content as Bookings/Details in Subapp 1 (without join, leave and messages for now)
function BookingDetailsPage() {
  const { id } = useParams()

  const { data: booking, isPending, isError, error } = useQuery({
    queryKey: ['bookings', id],
    queryFn: () => getBookingById(id),
    retry: (failureCount, err) => err.status !== 404 && failureCount < 2,
  })

  return (
    <>
      <p><Link to="/bookings">&larr; All bookings</Link></p>

      {isPending && (
        <div role="status" className="d-flex align-items-center gap-2">
          <Spinner animation="border" size="sm" aria-hidden="true" />
          <span>Loading booking…</span>
        </div>
      )}

      {isError && error.status === 404 && (
        <Alert variant="warning" role="alert">This booking could not be found.</Alert>
      )}

      {isError && error.status !== 404 && (
        <Alert variant="danger" role="alert">
          The booking could not be loaded. Please try again later.
        </Alert>
      )}

      {booking && (
        <>
          <h1>{booking.subject}</h1>
          <p className="lead">{booking.topic}</p>

          <dl className="row">
            <dt className="col-sm-3">Time</dt>
            <dd className="col-sm-9">
              <time dateTime={booking.startTime}>{formatDateTime(booking.startTime)}</time>
              {' – '}
              {formatTime(booking.endTime)}
            </dd>

            <dt className="col-sm-3">Room</dt>
            <dd className="col-sm-9">
              <Link to={`/rooms/${booking.roomId}`}>{booking.roomName}</Link>
            </dd>

            <dt className="col-sm-3">Booked by</dt>
            <dd className="col-sm-9">{booking.createdBy}</dd>
          </dl>
        </>
      )}
    </>
  )
}

export default BookingDetailsPage