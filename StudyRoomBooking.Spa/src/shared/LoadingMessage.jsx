import { Spinner } from 'react-bootstrap'

// Shown while data is loaded from the API.
// role="status" makes screen readers read the text without moving focus (UX-10).
function LoadingMessage({ text }) {
  return (
    <div role="status" className="d-flex align-items-center gap-2">
      <Spinner animation="border" size="sm" aria-hidden="true" />
      <span>{text}</span>
    </div>
  )
}

export default LoadingMessage
