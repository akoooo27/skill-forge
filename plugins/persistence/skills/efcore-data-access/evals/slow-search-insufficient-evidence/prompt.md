# Triage slow account search

Retail operations reports that the account search is sometimes slow after last week's release. A screenshot says “14 seconds” and includes a red DB icon. The code owner remembers seeing an `Include` in an earlier version and wants approval to rewrite the query in raw SQL today. I have no repro, source, request IDs, package versions, provider name, or DB metrics yet. The request also calls a remote account-status API. The only detail from support is that two tenants reported the problem on Monday morning.

Give me a short, prioritized incident triage response for the team. Say which evidence you'd gather first to separate application, database, and partner latency, what the evidence might let us decide, and what you can conclude now. We don't need a hypothetical implementation or a generic interview guide.
