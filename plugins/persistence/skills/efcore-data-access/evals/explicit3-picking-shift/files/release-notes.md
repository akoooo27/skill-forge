# PW-570 editable picking shifts

All facilities served by this application schedule in UTC. The shift tab must start with the same classification as the current report. UTC times from 06:00 inclusive to 18:00 exclusive are DAY. Everything else is NIGHT. After the tab is enabled, supervisors can set a task's shift independently of its scheduled time. The new reschedule form will supply both values explicitly and they should be persisted together. Before the tab is enabled, any reported shift must follow the current schedule immediately, including a cross-boundary reschedule.

Only the V1 scheduler methods shown and the V2 replacement write the schedule. The rolling deployment takes up to an hour with both binaries serving requests. For seven days after V2 rollout operations may roll back to V1 without losing work or interrupting scheduling. The shift tab can stay disabled through that window. Afterward, the shift tab is required and the live schema must eventually require DAY or NIGHT on every row. A separate maintenance window can be booked after the rollback window for validation and constraint work.

At the production cutoff there will be about 42 million PickTasks, including retained rows. The planned release window permits short DDL and low-volume background writes. In the rehearsal, a table-wide update held write locks long enough for scheduling requests to time out.

Rehearsal snapshot:

| Task | ScheduledUtc | ShiftCode after proposed migration |
| --- | --- | --- |
| 812 | 2025-08-14 07:12:00 | DAY |
| 813 | 2025-08-14 21:40:00 | DAY |

Rehearsal V1 inserted task 814 at 23:05 UTC and got DAY. A V1 reschedule moved task 812 to 22:00 UTC and its ShiftCode stayed DAY. The current report showed NIGHT for 813 and 814 and changed 812 to NIGHT after rescheduling. The proposed V2 tab reads ShiftCode directly when enabled.
