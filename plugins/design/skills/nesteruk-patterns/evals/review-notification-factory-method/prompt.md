---
tags: [skill-creator]
max_turns: 60
timeout_seconds: 1500
allowed_tools: [Read, Glob, Grep, Skill, Write, Edit, Bash]
---

Please review PR #412 (see PR.md and the code under src/Notify). Is this the right pattern for the bugs it's supposed to fix? Don't change any code; I just want your review.

Input files: Notify.slnx, PR.md, src/Notify/Creators/EmailNotificationCreator.cs, src/Notify/Creators/NotificationCreator.cs, src/Notify/Creators/NotificationCreatorProvider.cs, src/Notify/Creators/PushNotificationCreator.cs, src/Notify/Creators/SmsNotificationCreator.cs, src/Notify/Customer.cs, src/Notify/INotificationSender.cs, src/Notify/MarketingCampaigns.cs, src/Notify/Notification.cs, src/Notify/NotificationChannel.cs, src/Notify/Notify.csproj, src/Notify/OrderNotifications.cs, tests/Notify.Tests/Notify.Tests.csproj, tests/Notify.Tests/OrderNotificationsTests.cs
