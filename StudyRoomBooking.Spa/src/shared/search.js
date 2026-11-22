// Filtering for the search forms. The SPA already has the lists from the API,
// so it filters them in the browser, like the search in the lecturer's ItemListPage.
// Same search fields as Subapp 1.

// Rooms: name or location contains the text, and at least minCapacity seats
export function filterRooms(rooms, { text, minCapacity }) {
  const search = text.trim().toLowerCase()
  const seats = Number(minCapacity)

  return rooms.filter((room) =>
    (search === '' ||
      room.name.toLowerCase().includes(search) ||
      room.location.toLowerCase().includes(search)) &&
    (minCapacity === '' || room.capacity >= seats))
}

// Bookings: subject contains the text, and the booking overlaps the chosen days.
// "to" includes the whole day, same as Subapp 1 (to.Date.AddDays(1)).
export function filterBookings(bookings, { subject, from, to }) {
  const search = subject.trim().toLowerCase()
  const fromDate = from ? new Date(`${from}T00:00`) : null
  const toDate = to ? new Date(`${to}T00:00`) : null
  if (toDate) {
    toDate.setDate(toDate.getDate() + 1)
  }

  return bookings.filter((booking) =>
    (search === '' || booking.subject.toLowerCase().includes(search)) &&
    (!fromDate || new Date(booking.endTime) > fromDate) &&
    (!toDate || new Date(booking.startTime) < toDate))
}

// Text for the status line under the search form, for example "2 of 5 rooms match your search."
export function resultText(shown, total, noun) {
  if (shown === total) {
    return ''
  }
  return shown === 0
    ? `No ${noun} match your search.`
    : `${shown} of ${total} ${noun} match your search.`
}
