import { useQuery } from '@tanstack/react-query'
import { Link, useParams } from 'react-router-dom'
import { Alert, Spinner } from 'react-bootstrap'
import { getRoomById } from '../services/roomService.js'

// Same content as Rooms/Details in Subapp 1
function RoomDetailsPage() {
  const { id } = useParams()

  const { data: room, isPending, isError, error } = useQuery({
    queryKey: ['rooms', id],
    queryFn: () => getRoomById(id),
    // A room that doesn't exist won't appear by trying again
    retry: (failureCount, err) => err.status !== 404 && failureCount < 2,
  })

  return (
    <>
      <p><Link to="/rooms">&larr; All rooms</Link></p>

      {isPending && (
        <div role="status" className="d-flex align-items-center gap-2">
          <Spinner animation="border" size="sm" aria-hidden="true" />
          <span>Loading room…</span>
        </div>
      )}

      {isError && error.status === 404 && (
        <Alert variant="warning" role="alert">This room could not be found.</Alert>
      )}

      {isError && error.status !== 404 && (
        <Alert variant="danger" role="alert">
          The room could not be loaded. Please try again later.
        </Alert>
      )}

      {room && (
        <>
          <h1>{room.name}</h1>
          <p className="text-muted mb-1">{room.location}</p>
          <p>Capacity: {room.capacity}</p>
        </>
      )}
    </>
  )
}

export default RoomDetailsPage