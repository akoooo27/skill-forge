# GA-2621 remittance queue

The web client expects offset paging over AwaitingReview entries, with high priority first and oldest entries first within each priority. If both keys tie, lower entry ID comes first. The API validates nonnegative offsets and page sizes from 1 through 50. The client can only render the entry ID, reference, count and total of Posted payments, and text of the newest note. An entry with no Posted payment displays count zero and amount zero. An entry without notes has null note text. Notes recorded at the same instant use the higher note ID as the newest.

Within one response, the visible values for each row and the page membership must agree with one database snapshot. Across separate page requests, the queue is allowed to move as new remittances arrive or their priority changes.

During the 29 October close, a page of 40 entries produced 18,624 result rows and 7.9 MB of SQL response payload. The execution log shows one statement that selects the paged parent set and LEFT JOINs both Payments and ReviewNotes to it. One entry on this page had 24 payments and 35 notes and appeared 840 times in the result stream. The endpoint p95 went from 180 ms to 1.4 s. Denormalized totals and a cache are out of scope for this release.
