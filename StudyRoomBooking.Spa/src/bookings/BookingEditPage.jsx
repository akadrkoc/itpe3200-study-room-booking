import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { Alert } from 'react-bootstrap'
import BookingForm from './BookingForm.jsx'
import { isOwner } from './ownership.js'
import { useAuth } from '../auth/useAuth.js'
import { getBookingById, updateBooking } from '../services/bookingService.js'
import { getRooms } from '../services/roomService.js'
import { toDateTimeInput } from '../shared/formatDate.js'
import { getErrorMessages } from '../shared/errorMessages.js'
import LoadingMessage from '../shared/LoadingMessage.jsx'

// Same as Bookings/Edit in Subapp 1. Only the person who booked can edit.
function BookingEditPage() {
  const { id } = useParams()
  const { user } = useAuth()
  const navigate = useNavigate()
  const queryClient = useQueryClient()

  const bookingQuery = useQuery({
    queryKey: ['bookings', id],
    queryFn: () => getBookingById(id),
    retry: (failureCount, err) => err.status !== 404 && failureCount < 2,
  })

  const roomsQuery = useQuery({
    queryKey: ['rooms'],
    queryFn: getRooms,
  })

  const mutation = useMutation({
    mutationFn: (booking) => updateBooking(id, booking),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['bookings'] })
      navigate(`/bookings/${id}`)
    },
  })

  const booking = bookingQuery.data
  const rooms = roomsQuery.data

  return (
    <>
      <p><Link to={`/bookings/${id}`}>&larr; Back to booking</Link></p>
      <h1>Edit booking</h1>

      {(bookingQuery.isPending || roomsQuery.isPending) && <LoadingMessage text="Loading booking…" />}

      {bookingQuery.isError && bookingQuery.error.status === 404 && (
        <Alert variant="warning" role="alert">This booking could not be found.</Alert>
      )}

      {((bookingQuery.isError && bookingQuery.error.status !== 404) || roomsQuery.isError) && (
        <Alert variant="danger" role="alert">
          The booking could not be loaded. Please try again later.
        </Alert>
      )}

      {/* The API also refuses changes from others, this only explains it */}
      {booking && rooms && !isOwner(booking, user) && (
        <Alert variant="warning" role="alert">You can only edit your own bookings.</Alert>
      )}

      {booking && rooms && isOwner(booking, user) && (
        <BookingForm
          initialValues={{
            roomId: String(booking.roomId),
            subject: booking.subject,
            topic: booking.topic,
            startTime: toDateTimeInput(booking.startTime),
            endTime: toDateTimeInput(booking.endTime),
          }}
          rooms={rooms}
          submitLabel="Save changes"
          submitting={mutation.isPending}
          serverErrors={mutation.isError
            ? getErrorMessages(mutation.error, 'The changes could not be saved. Please try again.')
            : []}
          cancelTo={`/bookings/${id}`}
          onSubmit={(values) => mutation.mutate(values)}
        />
      )}
    </>
  )
}

export default BookingEditPage
