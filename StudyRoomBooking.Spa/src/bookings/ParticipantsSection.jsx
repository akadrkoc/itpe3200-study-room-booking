import { useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { Alert, Button } from 'react-bootstrap'
import { isOwner } from './ownership.js'
import { useAuth } from '../auth/useAuth.js'
import { getParticipants, joinBooking, leaveBooking } from '../services/bookingService.js'
import { getErrorMessages } from '../shared/errorMessages.js'
import LoadingMessage from '../shared/LoadingMessage.jsx'

// Join and leave on the booking page, same rules as the participants section in Subapp 1.
// The capacity rule and the other checks are done by the API (BookingService).
function ParticipantsSection({ booking }) {
  const { user } = useAuth()
  const queryClient = useQueryClient()
  const [result, setResult] = useState(null)

  // Names are email addresses, so they are only fetched for logged-in users
  const participantsQuery = useQuery({
    queryKey: ['bookings', String(booking.id), 'participants'],
    queryFn: () => getParticipants(booking.id),
    enabled: !!user,
  })

  // After joining or leaving, the count and the names are fetched again
  function refresh() {
    queryClient.invalidateQueries({ queryKey: ['bookings'] })
  }

  // The API explains why joining or leaving failed, for example "This booking is full."
  function showError(err) {
    setResult({
      variant: 'danger',
      text: getErrorMessages(err, 'Something went wrong. Please try again.').join(' '),
    })
  }

  const joinMutation = useMutation({
    mutationFn: () => joinBooking(booking.id),
    onSuccess: () => setResult({ variant: 'info', text: 'You joined the session.' }),
    onError: showError,
    onSettled: refresh,
  })

  const leaveMutation = useMutation({
    mutationFn: () => leaveBooking(booking.id),
    onSuccess: () => setResult({ variant: 'info', text: 'You left the session.' }),
    onError: showError,
    onSettled: refresh,
  })

  const participants = participantsQuery.data ?? []
  const hasEnded = new Date(booking.endTime) <= new Date()
  const owner = isOwner(booking, user)
  const isParticipating = !!user &&
    participants.some((p) => p.name.toLowerCase() === user.name.toLowerCase())
  const isFull = booking.participantCount >= booking.roomCapacity
  const busy = joinMutation.isPending || leaveMutation.isPending

  // Exactly one of these is shown. The order matters: an ended session shows no buttons for anyone.
  function renderAction() {
    if (hasEnded) {
      return <p className="text-muted">This session has ended.</p>
    }
    if (!user) {
      return (
        <p>
          <Link to="/login" state={{ from: `/bookings/${booking.id}` }}>Log in</Link> to join this session.
        </p>
      )
    }
    if (participantsQuery.isPending) {
      return <LoadingMessage text="Loading participants…" />
    }
    if (participantsQuery.isError) {
      return (
        <Alert variant="danger" role="alert">
          The participants could not be loaded. Please try again later.
        </Alert>
      )
    }
    if (owner) {
      // The person who booked counts as a participant and cannot leave (decided by the group)
      return <p>You booked this session.</p>
    }
    if (isParticipating) {
      return (
        <>
          <p className="mb-2">You are attending this session.</p>
          <Button variant="outline-secondary" disabled={busy} onClick={() => leaveMutation.mutate()}>
            Leave session
          </Button>
        </>
      )
    }
    if (isFull) {
      return <p>This session is full.</p>
    }
    return (
      <Button disabled={busy} onClick={() => joinMutation.mutate()}>Join session</Button>
    )
  }

  return (
    <section id="participants" className="mt-5" aria-labelledby="participantsHeading">
      <h2 id="participantsHeading" className="h4">Participants</h2>

      {result && (
        <Alert variant={result.variant} role={result.variant === 'danger' ? 'alert' : 'status'}>
          {result.text}
        </Alert>
      )}

      <p>{booking.participantCount} of {booking.roomCapacity} seats taken</p>

      {renderAction()}

      {/* Names are email addresses, so only logged-in users see them */}
      {user && participants.length > 0 && (
        <ul className="list-unstyled mt-3 mb-0">
          {participants.map((participant) => (
            <li key={participant.name}>{participant.name}</li>
          ))}
        </ul>
      )}
    </section>
  )
}

export default ParticipantsSection
