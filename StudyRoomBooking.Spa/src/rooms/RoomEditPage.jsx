import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { Alert } from 'react-bootstrap'
import RoomForm from './RoomForm.jsx'
import { getRoomById, updateRoom } from '../services/roomService.js'
import { getErrorMessages } from '../shared/errorMessages.js'
import LoadingMessage from '../shared/LoadingMessage.jsx'

function RoomEditPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const queryClient = useQueryClient()

  const { data: room, isPending, isError, error } = useQuery({
    queryKey: ['rooms', id],
    queryFn: () => getRoomById(id),
    retry: (failureCount, err) => err.status !== 404 && failureCount < 2,
  })

  const mutation = useMutation({
    mutationFn: (data) => updateRoom(id, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['rooms'] })
      navigate(`/rooms/${id}`)
    },
  })

  return (
    <>
      <p><Link to="/rooms">&larr; All rooms</Link></p>
      <h1>Edit room</h1>

      {isPending && <LoadingMessage text="Loading room…" />}

      {isError && (
        <Alert
            variant={error.status === 404 ? 'warning' : 'danger'}
            role="alert"
        >
            {error.status === 404
            ? 'This room could not be found.'
            : 'The room could not be loaded. Please try again later.'}
        </Alert>
      )}

      {room && (
        <RoomForm
          initialValues={room}
          submitLabel="Save changes"
          submitting={mutation.isPending}
          serverErrors={
            mutation.isError
              ? getErrorMessages(
                  mutation.error,
                  'The room could not be updated.'
                )
              : []
          }
          cancelTo={`/rooms/${id}`}
          onSubmit={(data) => mutation.mutate(data)}
        />
      )}
    </>
  )
}

export default RoomEditPage