# Explorer frontend

Angular application for the Explorer platform.

## Running

```bash
npm install
npm start
```

The app runs on `http://localhost:4200/`. Requests to `/api` and SignalR connections
to `/hubs` are proxied to the backend, which is expected on `http://localhost:5000`.

## Container image

The platform-owned `Dockerfile` builds the Angular application in a Node stage and
copies only the browser output into the final nginx image. The nginx configuration
serves Angular routes and forwards `/api` and `/hubs` to the `backend` Compose service.
Use the root `docker-compose.yml` to run the complete application.
