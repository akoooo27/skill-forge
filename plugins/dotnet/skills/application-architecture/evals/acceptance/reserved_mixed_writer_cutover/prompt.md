# Constrained migration decision

A .NET service stores customer contact preferences in one SQL table. A proposed replacement is a new `Preference` service with its own schema and API. The old service remains deployed for at least six weeks because two clients cannot upgrade together. During the transition, both old and new application versions may write. The product requires reads to reflect a successful change within two seconds. A rollback must be possible without losing accepted updates. There is no downtime window, and the team can add a small compatibility component but cannot coordinate client releases.

Recommend a migration and cutover sequence. Explain how writes and reads behave while both versions are active, how consistency is maintained, how rollback works, and what observable condition permits retiring the old path. State any assumption you need. Keep the response under 400 words. Leave the code unchanged and state your assumptions without asking questions.
