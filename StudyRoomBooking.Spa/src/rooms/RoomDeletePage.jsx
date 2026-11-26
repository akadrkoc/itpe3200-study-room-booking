import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { Alert, Button } from 'react-bootstrap'
import { deleteRoom, getRoomById } from '../services/roomService.js'
import { getErrorMessages } from '../shared/errorMessages.js'
import LoadingMessage from '../shared/LoadingMessage.jsx'

function RoomDeletePage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const queryClient = useQueryClient()

  const { data: room, isPending, isError, error } = useQuery({
    queryKey: ['rooms', id],
    queryFn: () => getRoomById(id),
    retry: (failureCount, err) => err.status !== 404 && failureCount < 2,
  })

  const mutation = useMutation({
    mutationFn: () => deleteRoom(id),
    onSuccess: () => {
      navigate('/rooms', { replace: true })
      queryClient.removeQueries({ queryKey: ['rooms', id] })
      queryClient.invalidateQueries({ queryKey: ['rooms'] })
    },
  })

  return (
    <>
      <p><Link to={`/rooms/${id}`}>&larr; Back to room</Link></p>
      <h1>Delete room</h1>

      {isPending && <LoadingMessage text="Loading room…" />}

      {isError && (
        <Alert variant={error.status === 404 ? 'warning' : 'danger'} role="alert">
          {error.status === 404
            ? 'This room could not be found.'
            : 'The room could not be loaded. Please try again later.'}
        </Alert>
      )}

      {room && (
        <>
          <Alert variant="warning">
            Are you sure you want to delete this room? This cannot be undone.
            Rooms with ongoing or future bookings cannot be deleted.
          </Alert>

          <dl className="row">
            <dt className="col-sm-3">Room</dt>
            <dd className="col-sm-9">{room.name}</dd>

            <dt className="col-sm-3">Location</dt>
            <dd className="col-sm-9">{room.location}</dd>

            <dt className="col-sm-3">Capacity</dt>
            <dd className="col-sm-9">{room.capacity}</dd>
          </dl>

          {mutation.isError && (
            <Alert variant="danger" role="alert">
              {getErrorMessages(
                mutation.error,
                'The room could not be deleted. Please try again.'
              ).join(' ')}
            </Alert>
          )}

          <div className="d-flex flex-wrap gap-2">
            <Button
              variant="danger"
              disabled={mutation.isPending}
              onClick={() => mutation.mutate()}
            >
              {mutation.isPending ? 'Deleting…' : 'Yes, delete room'}
            </Button>

            <Link className="btn btn-link" to={`/rooms/${id}`}>
              Keep room
            </Link>
          </div>
        </>
      )}
    </>
  )
}

export default RoomDeletePage