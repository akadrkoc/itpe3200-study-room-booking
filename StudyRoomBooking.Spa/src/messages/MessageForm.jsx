import { useState } from 'react'
import { Link } from 'react-router-dom'
import { Alert, Button, Form } from 'react-bootstrap'

// Shared by "write a message" on the booking page and the edit page,
// same as _MessageForm in Subapp 1. 440 characters, as agreed in the group.
function MessageForm({ initialContent = '', submitLabel, submitting, serverErrors, cancelTo, clearAfterSubmit, onSubmit }) {
  const [content, setContent] = useState(initialContent)
  const [formError, setFormError] = useState(null)

  async function handleSubmit(event) {
    event.preventDefault()

    // Only spaces counts as empty, same as [Required] in the API
    if (content.trim() === '') {
      setFormError('Please write a message.')
      return
    }
    setFormError(null)

    try {
      await onSubmit(content.trim())
      if (clearAfterSubmit) {
        setContent('')
      }
    } catch {
      // The page shows the error from the API through serverErrors
    }
  }

  const errors = formError ? [formError] : serverErrors

  return (
    <Form onSubmit={handleSubmit} style={{ maxWidth: '40rem' }}>
      {errors.length > 0 && (
        <Alert variant="danger" role="alert">{errors.join(' ')}</Alert>
      )}

      <Form.Group className="mb-3" controlId="messageContent">
        <Form.Label>Message</Form.Label>
        <Form.Control
          as="textarea"
          rows={3}
          required
          maxLength={440}
          aria-describedby="messageHelp"
          value={content}
          onChange={(e) => setContent(e.target.value)}
        />
        <Form.Text id="messageHelp">Up to 440 characters.</Form.Text>
      </Form.Group>

      <Button type="submit" disabled={submitting}>
        {submitting ? 'Saving…' : submitLabel}
      </Button>
      {cancelTo && <Link className="btn btn-link" to={cancelTo}>Cancel</Link>}
    </Form>
  )
}

export default MessageForm
