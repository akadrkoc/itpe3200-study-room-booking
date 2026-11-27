import { useMutation, useQueryClient } from '@tanstack/react-query'
import { Link, useNavigate } from 'react-router-dom'
import RoomForm from './RoomForm.jsx'
import { createRoom } from '../services/roomService.js'
import { getErrorMessages } from '../shared/errorMessages.js'

function RoomCreatePage() {
  const navigate = useNavigate()
  const queryClient = useQueryClient()

  const mutation = useMutation({
    mutationFn: createRoom,
    onSuccess: (created) => {
      queryClient.invalidateQueries({ queryKey: ['rooms'] })
      navigate(`/rooms/${created.id}`)
    },
  })

  return (
    <>
      <p><Link to="/rooms">&larr; All rooms</Link></p>
      <h1>New room</h1>

      <RoomForm
        initialValues={{ name: '', location: '', capacity: '' }}
        submitLabel="Create room"
        submitting={mutation.isPending}
        serverErrors={
          mutation.isError
            ? getErrorMessages(
                mutation.error,
                'The room could not be created. Please try again.'
              )
            : []
        }
        cancelTo="/rooms"
        onSubmit={(room) => mutation.mutate(room)}
      />
    </>
  )
}

export default RoomCreatePage