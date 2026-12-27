SQL Server 2022. A response must show a coherent view of its manifest roots and both
collections. The page order must be deterministic within that view. The dispatcher
accepts changes between HTTP requests, including between requests for different offsets.
The serializer reads ordinary materialized properties and does not access the database.

Correlated trace for hub 44, page one:
10:06:13.100 request r4e2 opens SNAPSHOT transaction t19
10:06:13.103 r4e2/t19 roots SELECT: Manifest 6018 StopTotal=3
10:06:13.106 r4e2/t19 stops SELECT: Manifest 6018 has 3 stops
10:06:13.110 r4e2/t19 notes SELECT, then commit and HTTP response
10:06:13.155 writer commits a fourth stop and sets StopTotal=4 in a single transaction
10:06:13.310 request r4e3 opens SNAPSHOT transaction t23
10:06:13.314 r4e3/t23 roots SELECT: Manifest 6018 StopTotal=4
10:06:13.319 r4e3/t23 stops SELECT: Manifest 6018 has 4 stops
10:06:13.324 r4e3/t23 notes SELECT, then commit and HTTP response

The incident screenshot combines a cached grid row from r4e2 with a developer tools view
of r4e3. Support compared StopTotal=3 to the four stops. The proposed patch changes
AsSplitQuery to AsSingleQuery. Last quarter this hub had pages with up to 140 stops and
65 notes for a single manifest. Several manifests share PromisedUtc values.
