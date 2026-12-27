An independent cinema is refactoring this method. A sold ticket can move to an open screening of the same film only if the requested numbered seat is free. Moving to the ticket's existing screening and seat is a successful no-op, even if that screening has since closed. On rejection the old ticket and both seat maps must be unchanged. This is sequential application code. Ticket and seat repositories share a transaction that rolls back all their writes on error. Existing callers expect the strings 'moved' and 'rejected' and use the existing ticket ID. Review the method and show a readable refactor or pseudocode that preserves the caller contract.

def move(ticket, target, seat):
    seats.release(ticket.screening_id, ticket.seat)
    if not target.open or seats.taken(target.id, seat):
        return 'rejected'
    tickets.replace_location(ticket.id, target.id, seat)
    seats.claim(target.id, seat)
    return 'moved'

Answer in at most 360 words.
