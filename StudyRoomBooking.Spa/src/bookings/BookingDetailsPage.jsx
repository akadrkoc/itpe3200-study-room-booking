import { useQuery } from '@tanstack/react-query'
import { Link, useParams } from 'react-router-dom'
import { Alert } from 'react-bootstrap'
import { isOwner } from './ownership.js'
import ParticipantsSection from './ParticipantsSection.jsx'
import MessagesSection from '../messages/MessagesSection.jsx'
import { useAuth } from '../auth/useAuth.js'
import { getBookingById } from '../services/bookingService.js'
import { formatDateTime, formatTime } from '../shared/formatDate.js'
import LoadingMessage from '../shared/LoadingMessage.jsx'

// Same content as Bookings/Details in Subapp 1
function BookingDetailsPage() {
  const { id } = useParams()
  const { user } = useAuth()

  const { data: booking, isPending, isError, error } = useQuery({
    queryKey: ['bookings', id],
    queryFn: () => getBookingById(id),
    retry: (failureCount, err) => err.status !== 404 && failureCount < 2,
  })

  return (
    <>
      <p><Link to="/bookings">&larr; All bookings</Link></p>

      {isPending && <LoadingMessage text="Loading booking…" />}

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

            {/* The API only sends the name to logged-in users */}
            {booking.createdBy && (
              <>
                <dt className="col-sm-3">Booked by</dt>
                <dd className="col-sm-9">{booking.createdBy}</dd>
              </>
            )}

          </dl>

          {/* Only the person who booked can edit or cancel */}
          {isOwner(booking, user) && (
            <div className="d-flex flex-wrap gap-2">
              <Link className="btn btn-primary" to={`/bookings/${booking.id}/edit`}>Edit</Link>
              <Link className="btn btn-outline-danger" to={`/bookings/${booking.id}/delete`}>
                Cancel booking
              </Link>
            </div>
          )}

          <ParticipantsSection booking={booking} />
          <MessagesSection bookingId={booking.id} />
        </>
      )}
    </>
  )
}

export default BookingDetailsPage