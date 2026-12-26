# Floodline incident brief

Floodline processes aerial imagery into flood extent maps for road crews. The primary region failed at incident minute 0. Its input queue was empty at failure, and completed products are already available. New imagery is held in a durable source buffer that the recovery region can read only once a route opens.

The source delivers 6 tile-equivalents per minute from minute 0 up to minute 10, then 10 per minute indefinitely. A tile-equivalent measures work. Use continuous rates and exact times, including fractions of a minute. At route opening, all buffered work is immediately admitted to the recovery queue. Later arrivals are admitted as they occur. Nothing can be processed before admission. A tile-equivalent counts as complete when its map output is committed. The recovery workers process admitted work oldest first at full available capacity whenever there is a backlog.

The standard route opens at minute 10 plus a slip of 0 to 4 minutes. At minute 2, the network team reports the exact slip, which then stays fixed. The original schedule assumes zero slip. The slipped schedule assumes four minutes. Replay measurements give the recovery pool a sustained rate of 14 tile-equivalents per minute, including output commits.

Either purchase requires approval by minute 3. A $4,000 worker reservation raises recovery capacity to 18 at minute 12, even if the route has yet to open. A $7,000 alternate route opens at minute 9 regardless of the reported slip and uses the standard recovery pool. The incident budget is $8,000. These are the only purchases available.

The duty manager must resume admission by minute 13 and clear all unfinished work by minute 22, including imagery arriving during recovery. Both deadlines are inclusive. Among plans that meet both deadlines, choose the lowest incident spend.
