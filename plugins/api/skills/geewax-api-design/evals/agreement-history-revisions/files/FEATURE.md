# LEGAL-204: Agreement history

Lawyers edit an agreement's terms many times during a negotiation. Today every PATCH overwrites the
previous text and the old wording is gone.

What we need:
1. See every earlier version of an agreement, newest first, and open any one of them.
2. Roll an agreement back to an earlier version when an edit was a mistake, without losing the record
   of what happened in between.
3. Occasionally a lawyer pastes confidential material into the terms by mistake. They need to remove
   that one version from the history for good.
4. SignFlow must get the customer to sign exactly the version the customer reviewed, even if a lawyer
   edits the agreement after it was sent for signature.

Please design the API changes (controllers and DTOs). Keep storage simple and in memory.
