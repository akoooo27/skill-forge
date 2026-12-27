A district heating operator bills monthly from cumulative meter readings. A building can receive a replacement meter midway through a billing period. A replacement records the final reading for the outgoing meter and the opening reading for the incoming meter. Both boundaries count for calculation and the new meter may start at a nonzero reading. The service already stores installation history and source records include meter IDs. The billing worker currently runs:

def usage(readings):
    values = sorted(readings, key=lambda r: r.timestamp)
    return max(0, values[-1].counter - values[0].counter)

Only this usage calculation needs refactoring. The billing service gives it one building and one billing period, has readings at the two period boundaries when data are complete, and can send explicit metering exceptions to staff rather than billing incomplete periods. Counters never roll over within a meter installation. Corrections to individual readings and rate calculations are handled elsewhere. Propose a compact replacement and walkthrough for an outgoing meter going from 830 to 890 and its replacement going from 15 to 55 within one period. Describe how it handles missing readings and a decrease on one meter. Answer in at most 360 words.
