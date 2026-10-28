import { NavLink, Outlet } from 'react-router-dom'
import { Container, Nav, Navbar } from 'react-bootstrap'

// The frame around every page, same as _Layout.cshtml in Subapp 1
function Layout() {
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