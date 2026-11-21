import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { Alert, Button, Card } from 'react-bootstrap'
import { deleteMessage, getMessageById } from '../services/messageService.js'
import { formatDateTime } from '../shared/formatDate.js'
import { getErrorMessages } from '../shared/errorMessages.js'
import LoadingMessage from '../shared/LoadingMessage.jsx'

// Same as Messages/Delete in Subapp 1: shows the message before it is deleted
function MessageDeletePage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const queryClient = useQueryClient()

  const { data: message, isPending, isError, error } = useQuery({
    queryKey: ['messages', id],
    queryFn: () => getMessageById(id),
    retry: (failureCount, err) => err.status !== 404 && failureCount < 2,
  })

  const mutation = useMutation({
    mutationFn: () => deleteMessage(id),
    onSuccess: () => {
      navigate(`/bookings/${message.bookingId}#messages`, { replace: true })
      queryClient.removeQueries({ queryKey: ['messages', id] })
      queryClient.invalidateQueries({ queryKey: ['bookings', String(message.bookingId), 'messages'] })
    },
  })

  const backTo = message ? `/bookings/${message.bookingId}#messages` : '/bookings'

  return (
    <>
      <p><Link to={backTo}>&larr; Back to session</Link></p>
      <h1>Delete message</h1>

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
        <>
          <Alert variant="warning">
            Are you sure you want to delete this message? This cannot be undone.
          </Alert>

          <Card className="mb-3" style={{ maxWidth: '40rem' }}>
            <Card.Body>
              <p className="mb-1" style={{ whiteSpace: 'pre-line' }}>{message.content}</p>
              <time className="text-muted small" dateTime={message.createdAt}>
                {formatDateTime(message.createdAt)}
              </time>
            </Card.Body>
          </Card>

          {mutation.isError && (
            <Alert variant="danger" role="alert">
              {getErrorMessages(mutation.error, 'The message could not be deleted. Please try again.').join(' ')}
            </Alert>
          )}

          <div className="d-flex flex-wrap gap-2">
            <Button variant="danger" disabled={mutation.isPending} onClick={() => mutation.mutate()}>
              {mutation.isPending ? 'Deleting…' : 'Yes, delete message'}
            </Button>
            <Link className="btn btn-link" to={backTo}>Keep message</Link>
          </div>
        </>
      )}
    </>
  )
}

export default MessageDeletePage
