# LED-88: Statement export

Partners want to download all transactions of an account for a date range as a CSV statement.

- Small accounts finish in seconds, but our largest accounts have tens of millions of transactions
  and an export takes 5 to 20 minutes.
- Partners want to show their users how far along an export is, and to cancel an export they no
  longer need.
- When an export finishes, the partner needs a link to download the CSV. When it fails, the partner
  needs to know why in a way their code can act on.

Design the API contract for this (controllers and DTOs). How we generate and store the CSV is out of
scope for this ticket.
