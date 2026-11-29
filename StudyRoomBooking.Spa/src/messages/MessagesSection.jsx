import { useEffect, useRef } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Link, useLocation } from 'react-router-dom'
import { Alert, ListGroup } from 'react-bootstrap'
import MessageForm from './MessageForm.jsx'
import { useAuth } from '../auth/useAuth.js'
import { createMessage, getMessages } from '../services/messageService.js'
import { formatDateTime, formatTime } from '../shared/formatDate.js'
import { getErrorMessages } from '../shared/errorMessages.js'
import LoadingMessage from '../shared/LoadingMessage.jsx'
import { isMessageAuthor } from '../bookings/ownership.js'

// Messages on the booking page, same as the messages section in Subapp 1.
// Everyone can read them, logged-in users can write, and only the author can edit or delete.
function MessagesSection({ bookingId }) {
  const { user } = useAuth()
  const queryClient = useQueryClient()
  const location = useLocation()
  const sectionRef = useRef(null)

  const messagesKey = ['bookings', String(bookingId), 'messages']

  const { data: messages, isPending, isError } = useQuery({
    queryKey: messagesKey,
    queryFn: () => getMessages(bookingId),
  })

  const createMutation = useMutation({
    mutationFn: (content) => createMessage(bookingId, content),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: messagesKey }),
  })

  // Coming back from editing or deleting a message (/bookings/5#messages)
  // scrolls down to the messages, like the anchor does in Subapp 1
  useEffect(() => {
    if (location.hash === '#messages' && messages) {
      sectionRef.current?.scrollIntoView()
    }
  }, [location.hash, messages])

  return (
    <section id="messages" ref={sectionRef} className="mt-5" aria-labelledby="messagesHeading">
      <h2 id="messagesHeading" className="h4">Messages</h2>

      {isPending && <LoadingMessage text="Loading messages…" />}

      {isError && (
        <Alert variant="danger" role="alert">
          The messages could not be loaded. Please try again later.
        </Alert>
      )}

      {messages && messages.length === 0 && <p className="text-muted">No messages yet.</p>}

      {messages && messages.length > 0 && (
        <ListGroup className="mb-4">
          {messages.map((message) => (
            <ListGroup.Item key={message.id}>
              {/* pre-line keeps the line breaks the writer typed. React shows the text as text, never as HTML. */}
              <p className="mb-1" style={{ whiteSpace: 'pre-line' }}>{message.content}</p>

              <div className="d-flex flex-wrap align-items-center gap-3 small">
                {/* Author name. Names are email addresses, so only logged-in users see them, like in Subapp 1 */}
                {user && message.createdBy && (
                  <span className="fw-semibold">{message.createdBy}</span>
                )}

                <time className="text-muted" dateTime={message.createdAt}>
                  {formatDateTime(message.createdAt)}
                </time>

                {/* Only the author sees Edit and Delete */}
                {isMessageAuthor(message, user) && (
                  <>
                    <Link to={`/messages/${message.id}/edit`}>
                      Edit<span className="visually-hidden"> message from {formatTime(message.createdAt)}</span>
                    </Link>
                    <Link to={`/messages/${message.id}/delete`} className="text-danger">
                      Delete<span className="visually-hidden"> message from {formatTime(message.createdAt)}</span>
                    </Link>
                  </>
                )}
              </div>
            </ListGroup.Item>
          ))}
        </ListGroup>
      )}

      {user ? (
        <MessageForm
          submitLabel="Post message"
          submitting={createMutation.isPending}
          serverErrors={createMutation.isError
            ? getErrorMessages(createMutation.error, 'The message could not be posted. Please try again.')
            : []}
          clearAfterSubmit
          onSubmit={(content) => createMutation.mutateAsync(content)}
        />
      ) : (
        <p>
          <Link to="/login" state={{ from: `/bookings/${bookingId}` }}>Log in</Link> to write a message.
        </p>
      )}
    </section>
  )
}

export default MessagesSection