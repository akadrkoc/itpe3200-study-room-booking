// Compares two user names without caring about upper and lower case.
// Returns false if one of them is missing, instead of crashing.
export function sameUser(a, b) {
  return typeof a === 'string' && typeof b === 'string' && a.toLowerCase() === b.toLowerCase()
}

// The API stores the creator's user name in createdBy, so ownership is checked by name.
// The API checks this again on the server, this only decides what to show.
export function isOwner(booking, user) {
  return sameUser(booking?.createdBy, user?.name)
}

// Same rule for messages: only the author sees Edit and Delete.
export function isMessageAuthor(message, user) {
  return sameUser(message?.createdBy, user?.name)
}