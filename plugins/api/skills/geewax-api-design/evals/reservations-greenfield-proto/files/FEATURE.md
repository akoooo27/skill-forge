# STAY-1: Reservations, first version

Partners need to:
- Create a reservation at one of our hotels: guest name, guest email, check-in date, check-out date,
  room type, number of guests. Creating a reservation charges the guest's card through our payment
  provider.
- Look up a reservation.
- List a hotel's reservations. Large hotel chains have millions of reservations; partners usually
  ask for "reservations at hotel X with check-in between two dates" and sometimes also by status.
- Change a reservation's dates, guest name or number of guests.
- Cancel a reservation, but only before the check-in date.

Partner systems retry calls automatically when a connection drops or times out. Last year, on our old
system, retries created duplicate bookings and double charges.

Design the gRPC API (proto with HTTP bindings) and stub the service so the project builds.
