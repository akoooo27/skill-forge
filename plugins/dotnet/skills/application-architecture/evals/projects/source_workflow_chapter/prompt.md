# Source judgment: Workflow guidance for a .NET platform team

Offline task. A .NET platform team is debating a workflow spanning a checkout API, a payment provider, and an inventory service. One proposal says a workflow chapter proves every step must use a message broker and a saga framework. Another says workflow guidance is irrelevant because the team deploys a single application today. Decide what the named sources can establish, what remains a local design choice, and what evidence or small experiment should guide the team's next step. Address failure handling and the effect of current deployment shape without turning the answer into a broad system design checklist.

Provide precise source chapter, section, or supplied path evidence where available. Separate what a source says from a .NET application recommendation. If you cannot verify a source detail offline, state the limit and what evidence you would check. Do not edit files or ask follow-up questions.

Named sources in the packet: Alex Xu, *System Design Interview*, supplied copy labeled “volume 2”; Sam Newman, *Building Microservices*, second edition, chapter 6.
