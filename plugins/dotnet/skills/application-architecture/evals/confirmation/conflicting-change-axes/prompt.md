# Choose a change plan for an existing application

Northwind Clinic runs a .NET 11 appointment application. Recommend a staged design for two independently changing requirements. State what to change now, what to defer, and how each choice affects operations and future change. You may choose a modest design; justify the boundaries and tradeoffs from these facts.

## Current system

One ASP.NET Core app serves reception staff and patients. `AppointmentController` validates requests, calculates available slots, writes appointments using `ClinicDbContext`, and sends confirmation email. The controller's slot calculation reads clinic hours, provider absences, and existing appointments. All tables share one SQL database. A nightly report reads appointments directly from SQL. There are 14 staff users, 2,000 patients, one region, and two developers. Deployments are monthly and the app has had no scaling or availability incident. Existing tests cover controller happy paths but do not run against a real database.

## Change requests

1. In six weeks, the clinic will add a second region. Each region has different opening hours, holidays, and providers. Appointment IDs must remain globally unique. Staff from one region must not view or change appointments from the other region. Patients can book in either region. Cross-region reporting is needed monthly, not in the live booking flow.
2. A procurement contract requires the patient confirmation to be sent through a new vendor within four weeks. The vendor has a different HTTP API, a 2 second typical response, occasional 20 second responses, and a documented idempotency key field. The clinic must still confirm a saved appointment when email delivery is delayed. Reception needs to see a clear `confirmation pending` state; retrying a send must not send duplicate messages.

There is no mandate to split deployment units, adopt a broker, or replace SQL. The vendor can be called directly over HTTPS. Management will fund at most 10 developer-days before region launch. Provide a coherent plan with concrete persistence/authorization and message-delivery behavior, sequencing, migration/testing concerns, and explicit tradeoffs. Do not assume the two requests share the same change boundary.
