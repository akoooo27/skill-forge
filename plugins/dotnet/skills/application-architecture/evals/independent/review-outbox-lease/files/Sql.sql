-- ClaimOneAsync atomically selects an unsent row or expired lease, sets a new random token,
-- and sets LeaseUntil = now + leaseDuration. Rows are ordered by CreatedUtc.
UPDATE Outbox SET LeaseToken = @token, LeaseUntil = @until
WHERE Id = @id AND SentUtc IS NULL AND (LeaseUntil IS NULL OR LeaseUntil <= @now);

-- MarkSentAsync:
UPDATE Outbox SET SentUtc = @sent, LeaseUntil = NULL
WHERE Id = @id AND LeaseToken = @token AND SentUtc IS NULL;
