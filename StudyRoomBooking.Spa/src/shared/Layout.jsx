import { NavLink, Outlet } from 'react-router-dom'
import { Button, Container, Nav, Navbar } from 'react-bootstrap'
import { useAuth } from '../auth/useAuth.js'

// The frame around every page, same as _Layout.cshtml in Subapp 1
function Layout() {
  const { user, logout } = useAuth()

  return (
    <>
      <a className="skip-link" href="#main-content">Skip to main content</a>

      <header>
        <Navbar expand="sm" bg="dark" data-bs-theme="dark" className="border-bottom mb-4">
          <Container>
            <Navbar.Brand as={NavLink} to="/">StudyRoom</Navbar.Brand>
            <Navbar.Toggle aria-controls="main-navbar" />
            <Navbar.Collapse id="main-navbar" className="justify-content-end">
              <Nav>
                <Nav.Link as={NavLink} to="/rooms">Rooms</Nav.Link>
                <Nav.Link as={NavLink} to="/bookings">Bookings</Nav.Link>
                <Nav.Link as={NavLink} to="/bookings/new">New booking</Nav.Link>
              </Nav>

              {/* Same as _LoginPartial in Subapp 1 */}
              <Nav className="ms-sm-3 align-items-sm-center gap-2">
                {user ? (
                  <>
                    <Navbar.Text>Hello {user.name}!</Navbar.Text>
                    <Button variant="outline-light" size="sm" onClick={logout}>Log out</Button>
                  </>
                ) : (
                  <>
                    <Nav.Link as={NavLink} to="/login">Log in</Nav.Link>
                    <Nav.Link as={NavLink} to="/register">Register</Nav.Link>
                  </>
                )}
              </Nav>
            </Navbar.Collapse>
          </Container>
        </Navbar>
      </header>

      <Container>
        {/* tabIndex lets the skip link move focus here */}
        <main id="main-content" tabIndex={-1}>
          <Outlet />
        </main>
      </Container>

      <footer className="border-top text-muted mt-5 py-3">
        <Container>StudyRoom &mdash; ITPE3200 group project</Container>
      </footer>
    </>
  )
}

export default Layout