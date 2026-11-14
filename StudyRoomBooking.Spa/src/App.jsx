import { Navigate, Route, Routes } from 'react-router-dom'
import Layout from './shared/Layout.jsx'
import NotFoundPage from './shared/NotFoundPage.jsx'
import RoomListPage from './rooms/RoomListPage.jsx'
import RoomDetailsPage from './rooms/RoomDetailsPage.jsx'

// Which page is shown for which address
function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        {/* The room list is the start page for now */}
        <Route index element={<Navigate to="/rooms" replace />} />
        <Route path="rooms" element={<RoomListPage />} />
        <Route path="rooms/:id" element={<RoomDetailsPage />} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  )
}

export default App