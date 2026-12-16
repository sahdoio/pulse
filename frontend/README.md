# Pulse frontend

Next.js (App Router), React, TypeScript and Tailwind CSS. Requires Node.js 24.

Run everything from the repository root with `make go`, or only this app with `make web`.

| Script | Purpose |
| --- | --- |
| `npm run dev` | Development server |
| `npm run build` | Production build |
| `npm run lint` | ESLint |
| `npm run typecheck` | Generate route types and run TypeScript |

`PULSE_API_URL` sets the backend address and defaults to `http://localhost:5080`. It is only read on the server.

## Structure

```text
src/
  app/                    Routes and layouts
  components/<module>/    UI for a module
  components/ui/          Form controls shared by modules
  services/<module>/      Calls to the backend API, including Server Actions
```

## Session

The login action forwards the API's `pulse_session` cookie to the browser as an HTTP-only cookie. `callApi` in `src/services/api.ts` sends it back to the API and redirects to `/login` when the session is no longer valid. The browser never calls the API directly.
