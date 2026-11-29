import { Navigate, Route, Routes } from 'react-router-dom'
import Layout from './shared/Layout.jsx'
import NotFoundPage from './shared/NotFoundPage.jsx'
import RoomListPage from './rooms/RoomListPage.jsx'
import RoomDetailsPage from './rooms/RoomDetailsPage.jsx'
import BookingListPage from './bookings/BookingListPage.jsx'
import BookingDetailsPage from './bookings/BookingDetailsPage.jsx'
import LoginPage from './auth/LoginPage.jsx'
import RegisterPage from './auth/RegisterPage.jsx'
import ProtectedRoute from './auth/ProtectedRoute.jsx'
import BookingCreatePage from './bookings/BookingCreatePage.jsx'
import BookingEditPage from './bookings/BookingEditPage.jsx'
import BookingDeletePage from './bookings/BookingDeletePage.jsx'
import MessageEditPage from './messages/MessageEditPage.jsx'
import MessageDeletePage from './messages/MessageDeletePage.jsx'
import RoomCreatePage from './rooms/RoomCreatePage.jsx'
import RoomEditPage from './rooms/RoomEditPage.jsx'
import RoomDeletePage from './rooms/RoomDeletePage.jsx'

// Which page is shown for which address
function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        {/* The room list is the start page for now */}
        <Route index element={<Navigate to="/rooms" replace />} />
        <Route path="rooms" element={<RoomListPage />} />
        <Route path="rooms/:id" element={<RoomDetailsPage />} />
        <Route path="bookings" element={<BookingListPage />} />
        <Route path="bookings/:id" element={<BookingDetailsPage />} />
        <Route path="login" element={<LoginPage />} />
        <Route path="register" element={<RegisterPage />} />

        {/* Pages that need a logged-in user */}
        <Route element={<ProtectedRoute />}>
          <Route path="bookings/new" element={<BookingCreatePage />} />
          <Route path="bookings/:id/edit" element={<BookingEditPage />} />
          <Route path="bookings/:id/delete" element={<BookingDeletePage />} />
          <Route path="messages/:id/edit" element={<MessageEditPage />} />
          <Route path="messages/:id/delete" element={<MessageDeletePage />} />
        </Route>

        {/* Pages that need the Admin role */}
        <Route element={<ProtectedRoute requireAdmin />}>
          <Route path="rooms/new" element={<RoomCreatePage />} />
          <Route path="rooms/:id/edit" element={<RoomEditPage />} />
          <Route path="rooms/:id/delete" element={<RoomDeletePage />} />
        </Route>

        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  )
}

export default App