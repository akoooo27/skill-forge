# Thursday transfer incident

West Quay Training submits exam sitting transfers to an external registrar. One .NET worker processes transfers and releases course-completion letters. Each letter is approved separately and uses the college’s training record. Exam registration has no bearing on letter eligibility.

On Thursday at 09:12, the registrar portal stopped returning immediate transfer receipts. For case T-418, the worker sent a request to move a candidate from Friday’s morning sitting to the accessible afternoon sitting. The connection timed out after upload. The worker restarted before writing an outcome. An operator paused the worker after T-418 reappeared in the queue. Thirty-seven approved letters are now waiting. The registrar confirms that uploaded requests can take effect after a timeout. Resubmissions can create separate transactions.

The 11:00 signed batch normally carries a terminal result per college case reference. It arrived with a manifest marking the transfer extract incomplete. T-418 is absent. A portal search shows the candidate in the afternoon sitting under T-390, an earlier transfer that was later reversed. The portal can display reversed entries until its overnight refresh. A terminal rejection in a complete batch guarantees the referenced request cannot take effect later.

When the batch or a case result is missing, Registry can open a trace with the registrar using the case reference and upload timestamp. Registrar support can issue written terminal proof with the same guarantees as a complete batch. Registry can record that proof. Exams staff control candidate notices and the local seating plan. Only the registrar can alter its roster.

Friday’s seating plan locks Thursday at 15:00. A confirmed outcome permits Exams to use the resulting sitting. If the transfer remains unconfirmed at lock, Exams can offer a reserved sitting next week and must withhold Friday admission. Any later roster correction requires registrar action. A Friday deferment already communicated to a candidate stands.
