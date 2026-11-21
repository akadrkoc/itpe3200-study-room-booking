import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { Alert } from 'react-bootstrap'
import MessageForm from './MessageForm.jsx'
import { getMessageById, updateMessage } from '../services/messageService.js'
import { getErrorMessages } from '../shared/errorMessages.js'
import LoadingMessage from '../shared/LoadingMessage.jsx'

// Same as Messages/Edit in Subapp 1. Only the text can change.
function MessageEditPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const queryClient = useQueryClient()

  const { data: message, isPending, isError, error } = useQuery({
    queryKey: ['messages', id],
    queryFn: () => getMessageById(id),
    retry: (failureCount, err) => err.status !== 404 && failureCount < 2,
  })

  const mutation = useMutation({
    mutationFn: (content) => updateMessage(id, content),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['messages', id] })
      queryClient.invalidateQueries({ queryKey: ['bookings', String(message.bookingId), 'messages'] })
      navigate(`/bookings/${message.bookingId}#messages`)
    },
  })

  const backTo = message ? `/bookings/${message.bookingId}#messages` : '/bookings'

  return (
    <>
      <p><Link to={backTo}>&larr; Back to session</Link></p>
      <h1>Edit message</h1>

      {isPending && <LoadingMessage text="Loading message…" />}

      {isError && error.status === 404 && (
        <Alert variant="warning" role="alert">This message could not be found.</Alert>
      )}

      {isError && error.status !== 404 && (
        <Alert variant="danger" role="alert">
          The message could not be loaded. Please try again later.
        </Alert>
      )}

      {message && (
        <MessageForm
          initialContent={message.content}
          submitLabel="Save changes"
          submitting={mutation.isPending}
          serverErrors={mutation.isError
            ? getErrorMessages(mutation.error, 'The changes could not be saved. Please try again.')
            : []}
          cancelTo={backTo}
          onSubmit={(content) => mutation.mutateAsync(content)}
        />
      )}
    </>
  )
}

export default MessageEditPage
