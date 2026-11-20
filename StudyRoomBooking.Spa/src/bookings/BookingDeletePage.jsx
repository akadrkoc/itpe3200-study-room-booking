import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { Alert, Button } from 'react-bootstrap'
import { isOwner } from './ownership.js'
import { useAuth } from '../auth/useAuth.js'
import { deleteBooking, getBookingById } from '../services/bookingService.js'
import { formatDateTime, formatTime } from '../shared/formatDate.js'
import { getErrorMessages } from '../shared/errorMessages.js'
import LoadingMessage from '../shared/LoadingMessage.jsx'

// Same as Bookings/Delete in Subapp 1: a page that asks before anything is deleted
function BookingDeletePage() {
  const { id } = useParams()
  const { user } = useAuth()
  const navigate = useNavigate()
  const queryClient = useQueryClient()

  const { data: booking, isPending, isError, error } = useQuery({
    queryKey: ['bookings', id],
    queryFn: () => getBookingById(id),
    retry: (failureCount, err) => err.status !== 404 && failureCount < 2,
  })

  const mutation = useMutation({
    mutationFn: () => deleteBooking(id),
    onSuccess: () => {
      navigate('/bookings', { replace: true })
      // The deleted booking is removed from the cache, and the list is fetched again
      queryClient.removeQueries({ queryKey: ['bookings', id] })
      queryClient.invalidateQueries({ queryKey: ['bookings'] })
    },
  })

  return (
    <>
      <p><Link to={`/bookings/${id}`}>&larr; Back to booking</Link></p>
      <h1>Cancel booking</h1>

      {isPending && <LoadingMessage text="Loading booking…" />}

      {isError && error.status === 404 && (
        <Alert variant="warning" role="alert">This booking could not be found.</Alert>
      )}

      {isError && error.status !== 404 && (
        <Alert variant="danger" role="alert">
          The booking could not be loaded. Please try again later.
        </Alert>
      )}

      {booking && !isOwner(booking, user) && (
        <Alert variant="warning" role="alert">You can only cancel your own bookings.</Alert>
      )}

      {booking && isOwner(booking, user) && (
        <>
          <Alert variant="warning">
            Are you sure you want to cancel this booking? This cannot be undone.
          </Alert>

          <dl className="row">
            <dt className="col-sm-3">Subject</dt>
            <dd className="col-sm-9">{booking.subject} &ndash; {booking.topic}</dd>

            <dt className="col-sm-3">Time</dt>
            <dd className="col-sm-9">
              <time dateTime={booking.startTime}>{formatDateTime(booking.startTime)}</time>
              {' – '}
              {formatTime(booking.endTime)}
            </dd>

            <dt className="col-sm-3">Room</dt>
            <dd className="col-sm-9">{booking.roomName}</dd>
          </dl>

          {mutation.isError && (
            <Alert variant="danger" role="alert">
              {getErrorMessages(mutation.error, 'The booking could not be cancelled. Please try again.').join(' ')}
            </Alert>
          )}

          <div className="d-flex flex-wrap gap-2">
            <Button variant="danger" disabled={mutation.isPending} onClick={() => mutation.mutate()}>
              {mutation.isPending ? 'Cancelling…' : 'Yes, cancel booking'}
            </Button>
            <Link className="btn btn-link" to={`/bookings/${id}`}>Keep booking</Link>
          </div>
        </>
      )}
    </>
  )
}

export default BookingDeletePage
