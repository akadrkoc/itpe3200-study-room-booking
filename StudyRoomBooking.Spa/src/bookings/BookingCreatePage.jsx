import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import { Alert } from 'react-bootstrap'
import BookingForm from './BookingForm.jsx'
import { createBooking } from '../services/bookingService.js'
import { getRooms } from '../services/roomService.js'
import { toDateTimeInput } from '../shared/formatDate.js'
import { getErrorMessages } from '../shared/errorMessages.js'
import LoadingMessage from '../shared/LoadingMessage.jsx'

// Same as Bookings/Create in Subapp 1
function BookingCreatePage() {
  const [searchParams] = useSearchParams()
  const navigate = useNavigate()
  const queryClient = useQueryClient()

  const { data: rooms, isPending, isError } = useQuery({
    queryKey: ['rooms'],
    queryFn: getRooms,
  })

  const mutation = useMutation({
    mutationFn: createBooking,
    onSuccess: (created) => {
      // The booking list is now out of date, so React Query fetches it again
      queryClient.invalidateQueries({ queryKey: ['bookings'] })
      navigate(`/bookings/${created.id}`)
    },
  })

  // Suggest the next full hour and two hours, same as Subapp 1.
  // roomId is set when coming from "Book this room" on a room page.
  const start = new Date()
  start.setHours(start.getHours() + 1, 0, 0, 0)
  const end = new Date(start)
  end.setHours(end.getHours() + 2)

  const initialValues = {
    roomId: searchParams.get('roomId') ?? '',
    startTime: toDateTimeInput(start),
    endTime: toDateTimeInput(end),
  }

  return (
    <>
      <p><Link to="/bookings">&larr; All bookings</Link></p>
      <h1>New booking</h1>

      {isPending && <LoadingMessage text="Loading rooms…" />}

      {isError && (
        <Alert variant="danger" role="alert">
          The rooms could not be loaded, so a booking can't be made right now. Please try again later.
        </Alert>
      )}

      {rooms && (
        <BookingForm
          initialValues={initialValues}
          rooms={rooms}
          submitLabel="Book room"
          submitting={mutation.isPending}
          serverErrors={mutation.isError
            ? getErrorMessages(mutation.error, 'The booking could not be saved. Please try again.')
            : []}
          cancelTo="/bookings"
          onSubmit={(booking) => mutation.mutate(booking)}
        />
      )}
    </>
  )
}

export default BookingCreatePage
