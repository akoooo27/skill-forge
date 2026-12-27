# FL-844 depot-local appointment dates

The date selector means the calendar day in the selected depot's configured time zone. The result includes appointments that start at local midnight and excludes appointments that start at the following local midnight. An appointment that began the day before is excluded even if it is still in progress. Both occurrences of an appointment time in a repeated local hour are eligible. Results are sorted by UTC start and then ID. Depot 41 uses Europe/Amsterdam. The API resolves and passes the proper depot time zone. The application and PostgreSQL session time zones are both UTC.

CI passed a filter comparison against a fixture representing a 24-hour UTC day. The staging request for depot 41 and day 2025-10-26 failed when binding the start parameter. The trace recorded start and end parameter values with DateTimeKind.Unspecified and the Npgsql error "Cannot write DateTime with Kind=Unspecified to PostgreSQL type 'timestamp with time zone', only UTC is supported."

A second branch removed the exception by converting the local start and setting the upper bound 24 elapsed hours later. The branch has not been tested on the incident date. The platform's time zone data reports that Amsterdam's UTC offset at 2025-10-26 00:00 is +02:00 and at 2025-10-27 00:00 is +01:00. Both local midnights are valid and unambiguous. The date selector is limited to the supported depot/date inventory, where those midnight conversions are valid and unambiguous.

| Depot ID | Appointment ID | StartsAtUtc |
| --- | --- | --- |
| 41 | 735 | 2025-10-25T21:59:59Z |
| 41 | 736 | 2025-10-25T22:00:00Z |
| 41 | 737 | 2025-10-26T00:30:00Z |
| 41 | 738 | 2025-10-26T01:30:00Z |
| 41 | 739 | 2025-10-26T22:45:00Z |
| 41 | 740 | 2025-10-26T23:00:00Z |
| 42 | 741 | 2025-10-26T11:00:00Z |
