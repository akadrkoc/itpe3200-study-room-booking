// The API stores the creator's user name in createdBy, so ownership is checked by name.
// The API checks this again on the server, this only decides what to show.
export function isOwner(booking, user) {
  return !!user && booking.createdBy.toLowerCase() === user.name.toLowerCase()
}
