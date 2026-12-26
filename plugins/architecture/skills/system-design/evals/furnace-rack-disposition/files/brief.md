# Furnace handover | 14:10

At 11:40 the scheduler sent a stress-relief start for rack R17 in Bay 2. The gateway logged transmission, then lost its connection before receiving an acknowledgment. The controller rebooted and the scheduler still shows Start pending. R17 is still in the bay. A feeder meter recorded a draw consistent with the full recipe, but Bays 2 and 3 share that feeder and Bay 3 had a job scheduled. A second heat cycle can make R17's parts unusable. The furnace will accept the same start ID again after a reboot.

The scheduler operator can pause dispatch for Bay 2. A start already buffered at the controller can still fire. The floor lead can engage a local start inhibit that survives reboot, inspect for an active cycle, and clear buffered starts. An active cycle must finish before the rack can be moved. The floor lead has a technician available now and hands over at 15:00.

Quality accepts R17 against its original order only with a completed in-spec trace tied to that rack and recipe. The controller's trace drive failed. A separate recorder sometimes exports a copy before a fault. Controls can check its export queue and the Bay 3 job log by 14:40. A recorder backup could surface tomorrow, or the trace could be gone for good.

Engineering has qualified R17 for a lower-grade order across the range of heat exposure it could have received today. Only the duty Quality supervisor can authorize that diversion. The supervisor is reachable until 14:50. Shipping can take the rack at 15:20 if authorization and floor clearance are in place. The lower-grade stamp at loading commits the rack to that order. Without a release, the floor crew can keep it on hold overnight.
