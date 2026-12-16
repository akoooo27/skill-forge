# PR #418: shipping quotes

Adds shipping quotes at checkout. There is one pricing rule today (carrier rate per kg, minimum 0.5 kg,
plus a 2.50 handling fee). I used Strategy + Abstract Factory + a Singleton registry so we can plug in
other pricing rules later without touching the service. Product has no other pricing rules planned.
The ParcelWay SDK is a third-party package we cannot change.
