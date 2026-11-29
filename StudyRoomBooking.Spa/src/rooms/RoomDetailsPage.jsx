import { useQuery } from '@tanstack/react-query'
import { Link, useParams } from 'react-router-dom'
import { Alert } from 'react-bootstrap'
import { getRoomById } from '../services/roomService.js'
import LoadingMessage from '../shared/LoadingMessage.jsx'
import { useAuth } from '../auth/useAuth.js'

// Same content as Rooms/Details in Subapp 1
function RoomDetailsPage() {
  const { id } = useParams()
  const { user } = useAuth()

  const { data: room, isPending, isError, error } = useQuery({
    queryKey: ['rooms', id],
    queryFn: () => getRoomById(id),
    // A room that doesn't exist won't appear by trying again
    retry: (failureCount, err) => err.status !== 404 && failureCount < 2,
  })

  return (
    <>
      <p><Link to="/rooms">&larr; All rooms</Link></p>

      {isPending && <LoadingMessage text="Loading room…" />}

      {isError && error.status === 404 && (
        <Alert variant="warning" role="alert">
          This room could not be found.
        </Alert>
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

          <div className="d-flex flex-wrap gap-2">
            <Link
              className="btn btn-primary"
              to={`/bookings/new?roomId=${room.id}`}
            >
              Book this room
            </Link>

            {user?.isAdmin && (
              <>
                <Link
                  className="btn btn-outline-secondary"
                  to={`/rooms/${room.id}/edit`}
                >
                  Edit room
                </Link>

                <Link
                  className="btn btn-outline-danger"
                  to={`/rooms/${room.id}/delete`}
                >
                  Delete room
                </Link>
              </>
            )}
          </div>
        </>
      )}
    </>
  )
}

export default RoomDetailsPage