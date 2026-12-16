# PR #412: Factory Method for notifications

Fixes BUG-77 and BUG-81. In both bugs someone built a `Notification` with arguments meant for another channel:

- **BUG-77**: an email subject ended up where the SMS sender ID goes, and the carrier rejected the messages.
- **BUG-81**: `flag: true` was passed meaning "send as HTML" to a push notification, where it means "silent", so customers never saw it.

This PR applies the Factory Method pattern (as in Nesteruk's *Design Patterns in .NET 6*, ch4): each channel gets a creator subclass, `NotificationCreatorProvider` picks the creator for a channel, and the order notifications now go through the creators. The SMS creator also trims sender IDs to 11 characters.

Reviewers: is this the right pattern for these bugs? Anything you'd change?
