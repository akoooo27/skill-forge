A museum loans objects to other institutions. A transit pass is for one object and purpose. Only its issuing registrar can revoke it. A pass can be marked used exactly once by an officer, only while issued and unexpired. Expiration is exclusive. Used passes cannot be revoked, and revoked passes cannot be used. Retries are outside this review. Stored historical passes may already be used or revoked. Review this inline implementation and propose the smallest corrected command API and state checks. Describe the result of presenting a revoked pass and the result at exactly the expiration timestamp. Assume issuer IDs and officer credentials can be verified by the application and the timestamps supplied by it are trusted.

class TransitPass:
    def use(self, now):
        if now > self.expires_at: return False
        self.state = 'used'
        return True
    def revoke(self, employee_id):
        if employee_id: self.state = 'revoked'

At most 360 words.
