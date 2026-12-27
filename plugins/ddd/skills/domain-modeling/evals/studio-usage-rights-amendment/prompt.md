A stock photography studio signs licenses that record allowed countries. Signed terms must stay available exactly as signed. A signed amendment may expand the countries from its effective instant. Future amendments are allowed, equal effective instants are rejected for a license, and retroactive amendments are forbidden. A usage check supplies an occurrence instant and must find the effective rights for that instant regardless of query time. The legacy license row has signed_at and countries as originally signed. No amendments have been issued yet. Refactor this proposed implementation.

def expand(license, signed_amendment, new_countries):
    license.countries |= new_countries
    save(license)

def allowed(license, country, occurred_at):
    return country in license.countries
