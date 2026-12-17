# Team Profiles

Small internal app. The React SPA in `web/` is built into `src/Api/wwwroot` and shipped in the same
container image as the API (see Dockerfile), so the browser always loads the SPA from the API it talks
to. Nothing else calls `/api`: no mobile app, no other services, no public consumers.
