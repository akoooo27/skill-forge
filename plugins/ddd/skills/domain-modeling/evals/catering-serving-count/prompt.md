A caterer quotes a planned guest count and later accepts a guaranteed count. Planned count can change freely before service. The current guarantee can be replaced until 72 hours before service, including the instant exactly 72 hours before. Billing uses the final accepted guarantee, and an event cannot be billed before any guarantee is accepted. All counts must be positive whole numbers. Refactor this pseudocode, showing the operations and information needed to handle service-time changes. Operations says a service-time change moves the deadline for future guarantee changes but never retroactively invalidates an accepted guarantee.

    update(event, count, guaranteed):
        event.count = count
        event.guaranteed = guaranteed
    bill(event):
        return event.count * event.rate

Keep your answer under 360 words.
