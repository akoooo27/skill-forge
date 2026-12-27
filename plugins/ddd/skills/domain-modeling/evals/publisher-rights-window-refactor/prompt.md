A publisher gates access to a digital title by territory. A license can contain multiple separately granted windows per territory, and revocation targets the grant ID. All timestamps are UTC. Every stored window has a unique grant ID and valid start and end times. A window includes its start and excludes its end. Overlapping windows are legal. Any unrevoked window covering the requested territory and instant grants access. The UI also shows the earliest instant after now when access switches from allowed to disallowed. It returns no instant when access is currently denied. Review the implementation and sketch a refactor that implements both queries from the same rules.

    def can_read(grants, territory, now):
        g = next(g for g in grants if g.territory == territory)
        return not g.revoked and g.start <= now <= g.end

    def ends_at(grants, territory, now):
        return max(g.end for g in grants if g.territory == territory)

Answer in at most 360 words.
