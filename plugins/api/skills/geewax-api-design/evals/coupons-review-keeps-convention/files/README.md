# Promo API

Internal API for promotions. Clients: the marketing team's back-office web app and the checkout
service. Both are ours, but they ship on their own schedules, separately from this API.

House conventions (please follow them in new endpoints):
- Routes under /api/{resource}, integer ids.
- Lists take ?offset=&limit= (limit defaults to 50, max 200) and return Page<T>.
- Updates are PATCH with nullable fields: null means "leave unchanged".
- State changes are POST /api/{resource}/{id}/{action}, for example /activate.
