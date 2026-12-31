# Frontend

Mandatory patterns for `frontend/`. The root `AGENTS.md` holds the project context and
the rules that apply to both tiers; this file adds the frontend-specific ones. If a
pattern you are about to write is not described here, stop and ask.

The guiding constraint: students are frontend novices who know HTML, CSS, JavaScript
and the basics of React, and nothing about Angular. Favour code they can read over code
that is clever. Do not mirror the backend layering — there are no invariants to protect
and no persistence to abstract. The architecture is three rules inside a module
(use-case groups, pages and presentational components, queries in the page and commands
in the group's service) plus one rule between modules: they never import from each
other. Nothing more.

## Shape

Single `ng new` workspace on the current Angular major (v22 at the time of writing).
One application. No Nx, no libraries, no `NgModule`, no component library. Standalone
components only, zoneless, `OnPush` by default (both are the `ng new` defaults; do not
opt out of either).

The platform-owned multi-stage `Dockerfile` builds the application and the final nginx
image contains only the browser output. Its `nginx.conf` serves Angular routes and
proxies `/api` and `/hubs` to the backend Compose service. Feature modules keep using
relative URLs and do not add container-specific configuration.

```
frontend/src/
  styles.scss                @use of the four partials below, nothing else   [platform]
  styles/
    _tokens.scss             colours, spacing, radius, type as CSS custom properties
    _base.scss               reset, body, headings, links
    _layout.scss             page container, stack, grid helpers
    _components.scss         global classes: button, icon button, card, form field,
                             filters, list refresh, table
  environments/              environment.ts (production) and
                             environment.development.ts (swapped in by
                             fileReplacements): the GA4 measurement ID       [platform]
  app/
    core/                    auth (state, interceptor, login, register), home,
                             privacy, app.routes.ts                           [platform]
                             job-reading/: the administrator's jobs page at
                             /admin/jobs, guarded by auth/role-guard.ts       [platform]
                             navigation/: the header's Administration group   [platform]
    shared/
      README.md              index of the shared components and global classes, in
                             Serbian: when to use which                       [platform]
      util/
      api/                   shared types (PageResult, ProblemDetails,
                             ImageReferenceDto, CoordinatesDto), mirror the
                             server, no client-only fields                     [platform]
      image-uploading/       image upload, see "Shared image upload" below     [platform]
        image-upload/        presentational section: thumbnails, picker, errors
        image-uploading.ts   service: upload, delete, deleteAll
      geographic-map/        presentational Leaflet map, see "Shared map and
                             explorer position" below                          [platform]
      explorer-positioning/  explorer position, see "Shared map and explorer
                             position" below                                   [platform]
        explorer-positioning.ts  service: move
      analytics/             consent choice and GA4 events, see its README.md  [platform]
      navigation/            header items by role, see its README.md          [platform]
      copy-link/             "Copy link" button, see "Shared copy link and
                             return after sign-in" below                       [platform]
      confirmation/          presentational parts of a list page, see "Shared
      empty-state/           list page components" below                       [platform]
      filter-bar/
      list-state/
      pagination/
    modules/
      <name>/
        api/                 this module's DTO types, mirror the server, no client-only fields
        tour-browsing/       one folder per use-case group, named as on the backend
          tour-list/         a page: named in the routes file, declares its resource
            tour-list.ts
            tour-list.html
            tour-list.scss
          tour-card/         a presentational component, used by the pages next to it
        tour-authoring/
          create-tour/
          my-tours/
          tour-authoring.ts  the group's service: its commands, nothing else
        <name>.routes.ts     the module's routes, lazy-loaded by core/app.routes.ts
        notifications/       optional notification handlers owned by this module;
          notification-providers.ts  registration entry point for app.config.ts
        navigation/          optional header items of this module;
          navigation-providers.ts    registration entry point for app.config.ts
```

A module is a flat list of use-case groups. A group is a flat list of component
folders plus at most one service file. That is the whole layout, and it follows the
2025 Angular style guide: organise by feature, never by type, so there are no
`pages/`, `components/` or `services/` folders. Three rules place any file:

1. A group is the set of screens serving one user goal. Reuse the backend's
   application-layer group names (`blog-reading`, `blog-authoring`). A component that
   only appears inside another group's screen lives with that screen; the frontend has
   fewer groups than the backend because it groups screens, not operations. A page's
   commands go into its own group's service even when the backend serves them from a
   different group.
2. Every component gets its own folder inside its group, exactly what
   `ng generate component` produces: `tour-list.ts`, `tour-list.html`,
   `tour-list.scss`, no `.component` suffix. Generate with `ng g c tour-browsing/tour-list`
   from the module folder. A client-only type is exported from the file of the
   component whose input or output uses it; other components import it from there.
3. Queries live in the page as an `httpResource`; commands live in the group's
   service. A page that runs a command reloads its own resource afterwards.

The smart/dumb split is visible in the code rather than in folder names: the routes
file lists every page, a page may inject services, a presentational component injects
nothing.

## Rules

- A module may import from its own folder, from `shared/`, and from `core/auth` (the
  current user). Nothing else, and never anything from another module.
- Enforced by `no-restricted-imports` in `eslint.config.js` (`angular-eslint`, flat
  config), one block per module whose regex names the sibling modules. It runs locally with `npm run lint` and in CI on every push to
  `main` or `development` and every pull request. This is a lint rule, not a compiler guarantee. Unlike
  the backend, nothing structurally prevents a violation.
- Routes are lazy-loaded per module with `loadChildren` from `core/app.routes.ts`. That
  file is platform-owned and set up once.
- A module may expose `notifications/notification-providers.ts` as a second, narrow
  public entry point. Only platform-owned `app.config.ts` imports its provider function.
  It registers the module's notification handlers in the root injector with `multi: true`.
  Keep this entry point and its handler imports small: they are loaded at startup, while
  pages and route tables remain lazy-loaded. A feature team owns its handler and string
  type identifiers; adding a new type does not change `shared/`.
- `shared/notifications/` owns the handler interface, injection token and dispatcher.
  A handler declares `supportedTypes` and may build its module's public route from the
  notification's optional `EntityId` (`Guid`). The dispatcher rejects duplicate type registrations and treats an
  unregistered type safely. Shared never imports a feature module or its type identifiers.
- A module may expose `navigation/navigation-providers.ts` as another narrow public entry point,
  also imported only by `app.config.ts`. Its function returns `provideNavigation({ ... })` with
  the module's header items and their roles. The file holds data only and imports no pages or
  routes, because it is loaded at startup. When a route changes, this file changes with it.
  `shared/navigation/README.md` shows how to register an item and choose its roles. The menu
  never protects a page; the server and `roleGuard` do.
- A module uses another module in exactly two ways. To show the other module's screen,
  navigate to its route with `routerLink`; a URL is plain text, so nothing is imported.
  To show the other module's data, the module's own backend composes it through
  `Contracts` and returns it in the module's own DTO, so the page reads only its own
  module's endpoints, and the page's DTO is mirrored in the module's own `api/`. There
  is no third way: a module never uses another module's component or type, never calls
  another module's endpoints, and never shares state with it.
- A module's route paths are its only surface toward other modules. Renaming or
  removing a path another module links to is a cross-team change; flag it.
- The legitimately shared state is the current user (identity, roles) in `core/` and
  the analytics consent choice in `shared/analytics/`, both owned by the platform team.
  Modules read the user and send events through `Analytics`; only the platform writes
  either state.

## The Angular subset

Students learn exactly this subset and the code uses nothing outside it. Adding a
construct means adding a lesson, so treat it as a platform decision.

- Components: standalone, `inject()` for dependencies (never constructor injection),
  `input()` / `output()` signals (never decorators), `host` property (never
  `@HostBinding`), `protected` members read by the template, `readonly` on
  framework-initialised properties.
- Templates: built-in control flow (`@if`, `@for`, `@switch`), `class` and `style`
  bindings. No `*ngIf`, `*ngFor`, `NgClass`, `NgStyle`. No template reference
  variables (`#name`); every value the user types goes through Signal Forms.
- State: `signal()` and `computed()`. `effect()` only when a signal must
  drive something outside the component tree, and it needs a reason. Page-scoped state, including its read resources, lives in the page.
  State that outlives a page lives in a service holding signals, `providedIn: 'root'`.
- HTTP: `httpResource()` in the page for reads (it carries loading and error state as
  signals, and a fresh one is created on every visit); `HttpClient` with
  `firstValueFrom` in the group's service for writes. Functional interceptors
  (`HttpInterceptorFn`, `withInterceptors`) in `core/`.
- Forms: Signal Forms (`form()`, `FormField`, validators from
  `@angular/forms/signals`). No Reactive Forms, no template-driven forms. A file input
  is not typed text: the component reads `files` from the `(change)` event's target.
- Leaving a page: `inject(DestroyRef).onDestroy(...)` and a `host` listener
  `'(window:pagehide)'` delete images the page uploaded and did not save; `onDestroy` also
  stops a periodic check (next bullet). Nothing else runs on leaving a page.
- Periodic check: a `setInterval` started on the page, stopped with `clearInterval` in
  `inject(DestroyRef).onDestroy(...)` and when the work it serves ends; a new check does not
  start while the previous one is pending. Used only when a card requires repetition
  (E22, G22, and Games' group hunt waiting room, group hunt game and game plan countdown);
  the group hunt game's check goes on after the hunt, reading the offer "Stay a team" until
  its ten minutes run out. The map README has the example.
- Routing: `router-outlet`, `routerLink`, `loadChildren`, route parameters bound as
  signal inputs via `withComponentInputBinding`; `inject(Router)` only for navigation
  after a command. Platform exception: the header in `app.ts` reads the current page from the
  `Router.lastSuccessfulNavigation` signal, to close its menu and highlight the current group.
- Role guard: each route whose page requires a role gets
  `canActivate: [roleGuard('...')]` with that role, route by route, never on a whole
  module. `roleGuard` in `core/auth/role-guard.ts` reads `Auth.user()` and sends a user
  without the role to the home page. A page requires a role when the reads it needs on
  load are all restricted to that role on the server, or, for a form with no read on
  load, when its command is. Public pages have no guard, for example Social's public
  page for a shared experience, `experiences/:id`; that exemption covers only this route,
  not its siblings such as `experiences/mine` and `experiences/create`.
- No RxJS in student code. `Observable` appears only as the return type of `HttpClient`
  writes, immediately awaited. No NgRx, no facades. Platform exception: `Analytics` in
  `shared/analytics/` subscribes to `router.events` to record page views; modules never
  see RxJS.
- Real-time conversation pages use `@microsoft/signalr` directly in the owning page.
  The page builds an authenticated `HubConnection` with `accessTokenFactory`, joins a
  server-authorized conversation group, and uses `withAutomaticReconnect()`. After a
  reconnect it joins the group again and catches up through its HTTP cursor resource;
  SignalR events are notifications to re-read state, never the source of message content.
  Stop the connection through `DestroyRef.onDestroy`. Shared presentational components
  never create a connection. A page with a temporary mute schedules one timeout for its
  expiry, replaces that timeout when the server state changes, and clears it on destroy.
- Environment files in `src/environments/` are a platform construct: they hold the GA4
  measurement ID and nothing else, and only `shared/analytics/` imports them.

## Styling

Shared icons use the `material-symbols` outlined font loaded in `src/styles/_base.scss`.
Render a symbol with `<span class="material-symbols-outlined" aria-hidden="true">icon_name</span>`;
an icon-only button also needs an `aria-label` describing its action.

No component library. Styling is plain SCSS, deliberately minimal: elegant defaults in
lean files that students extend, not a design system. The four global partials in
`src/styles/` are platform-owned and short. Theming means editing `_tokens.scss` and
nothing else; every colour, spacing and font value elsewhere refers to a custom property
defined there.

Where a style goes, in order:

1. A token value changes: `_tokens.scss`.
2. A class used by more than one module: `_components.scss` or `_layout.scss`. Adding a
   global class is shared code and follows the same promotion rule as `shared/`.
3. Everything else: the component's own `.scss`, under default (emulated) encapsulation.
   Never `::ng-deep`.

Do not hand-roll a design system, do not add utility-class frameworks. Visual consistency
comes from the shared list page components (below) and the global classes, both indexed in
`shared/README.md`; new pages use them instead of local versions. Existing module pages move
to them one by one, as their teams agree with the platform team. A new shared component or
global class is a platform decision and needs at least two modules that repeat the element.

## Conventions

- In feature modules, DTO types mirror the backend's Application DTOs one to one: one
  file per module in `modules/<name>/api/`, shared envelope types in `shared/api/`, so
  the import boundary covers types as well. Client-only types follow rule 2 above.
  There is no `models/` folder; a client-only type with no single owning component is
  a case to raise, not a reason to invent one. There is no generator. The change that alters a DTO on the
  backend also updates the mirrored type in the same commit, and nothing else ever
  touches these files: no client-only fields, no renames, no extra types. Mapping
  rules: enum to a union of string literals, `Guid` and `DateTime` to `string`,
  nullable to `| null`, nested DTO to a nested interface, collection to an array.
  A field the client does not use is still mirrored.
- A page component owns the interaction: it declares its read resource, injects its
  group's service for commands, and passes plain values down to presentational
  components, which take `input()`s and raise `output()`s and inject nothing.
- An image is stored by a module as its reference string, `/api/shared/images/{fileName}`,
  and shown with `<img [src]="reference">`.
- A feature whose key step the team wants to see in GA4 adds one event method to
  `Analytics` and calls it after its command succeeds; follow
  `shared/analytics/README.md`. Page views need nothing, the service records every route.
- Do not produce Vitest tests unless specifically instructed. Frontend testing is not
  taught; it is a platform-team assignment.

## Shared list page components

New pages use these five presentational components for what they cover. Each folder in
`shared/` has a README in Serbian with the inputs and an example; `shared/README.md` shows how
a page combines them and how to bring an existing page in line. `core/job-reading/job-list/`
and `shared/notifications/notification-reading/notification-list/` are the working examples.

- `<app-confirmation>` stands in place of an element's buttons, never as a dialog. It is
  required before an irreversible action and allowed before a reversible one
  (`[irreversible]="false"`).
- `<app-filter-bar>` shows an optional search field, dropdowns and "Reset filters". The page
  owns the Signal Form and passes its fields.
- `<app-list-state>` shows "Loading...", or the error with "Try again", in place of the list.
- `<app-empty-state>` shows an icon, a message and an optional link when the list has no items.
- `<app-pagination>` shows the current page, the page count and the total of a `PageResult`.

The page wires them:

- At most one confirmation is open. While its command is pending, no other can open. A failure
  stays inside the confirmation, except a 404, which closes it, reloads the list and shows the
  message above the list. Cancelling after a failure reloads the list.
- `httpResource` drops its value when the request address changes, so the page remembers the
  shown list in a signal before it changes the page or the filter, and shows it until the new
  one arrives. The requested filter is a signal of its own, set after that; the address never
  reads the form.
- While the list loads, the shown list stands in the global `.list-refresh` frame, which fades
  it and shows "Loading..." above it. The pagination and the buttons in the list are disabled.
  The filter bar is not, because a click on it right after typing in the search field would be
  lost; it is disabled only while a command is pending.
- A filter change or reset returns to page 1. When a command removes the only item of a page
  greater than 1, the page lowers `page` before reading again.
- The empty state shows only when `totalCount` is 0. An empty page with a total above zero
  shows "Nothing on this page." and keeps the pagination.

## Shared image upload

`shared/image-uploading/` is the one way a module form accepts images. The section
`<app-image-upload>` is presentational: inputs `images` (`UploadedImage`: reference and
`fileKey`, the key of the file it was uploaded from, or `null` for an image of saved
content), `pending` (`File[]` being uploaded), `errors` (`ImageUploadError`: file name and
reason) and `maxImages`; outputs `filesSelected` (`File[]`) and `removeImage` (a
reference). It rejects files over 5 MB and files beyond `maxImages` itself and lists them
with the other errors, so those never reach the page. It skips, silently, a file already
in `images` or `pending` (same name, size and last change, see the exported `fileKey`).
`ImageUploading` is a plain command service:
`upload(file)` returns the reference, `delete(reference)`, and `deleteAll(references, keepalive)`,
which fires one delete per reference without waiting and ignores failures, for leaving the
page; with `keepalive` the request survives a closed tab (needs `withFetch()`, set in
`app.config.ts`).

The page that embeds the section wires it:

- It injects `ImageUploading` and keeps `images`, `pending` and `errors` in its own signals,
  plus the list of references uploaded from this form (on a create form, that is `images`).
- Errors describe the latest action only: the section clears its own rejections on every
  selection and removal, and the page empties `errors` at the start of both handlers.
- On `filesSelected`, for each file: add the file to `pending`, `await upload(file)`, then
  remove that file from `pending` and add `{ reference, fileKey: fileKey(file) }` to
  `images`, or on failure add `{ fileName, reason: serverMessage(failure, ...) }` to
  `errors`. Images of already saved content enter `images` with `fileKey: null`.
- On `removeImage`: `await delete(reference)`, then remove it from `images`; on failure add
  an error and keep the thumbnail. An image the form did not upload is only removed from
  the list.
- The save button is disabled while `pending` is not empty. After a successful save the
  page empties the uploaded list, then navigates.
- `inject(DestroyRef).onDestroy(...)` calls `deleteAll(uploaded, false)`; "Cancel" only
  navigates away. Closing or reloading the tab does not destroy the page, so the page's
  `host` listens to `'(window:pagehide)': 'onPageHide()'`, which calls
  `deleteAll(uploaded, true)`.

## Shared map and explorer position

`shared/geographic-map/` is the one map a module page shows. `<app-geographic-map>` is
presentational: inputs `pins` (`MapPin[]`), `zones` (`MapZone[]`), `center`
(`MapCoordinate | null`), `path` (`MapCoordinate[] | null`),
`selectionEnabled`, `showSelectedLocation` (default `true`), `simulatorEnabled`,
`explorerPosition` (`MapCoordinate | null`), `circle` (`MapCircle | null`) and `route`
(`MapCoordinate[] | null`); outputs `pathLengthKm` and `routeLengthKm` (both
`number | null`), `routeFailed` (no value), `locationSelected` and `explorerMoved` (both
`MapCoordinate`), `pinSelected` and `zoneSelected` (both `string`), and `boundsChanged`
(`MapBounds`). At most one click mode is on at a time: with
`selectionEnabled` a click moves the selected-location marker (drawn only while
`showSelectedLocation` is `true`, so a page that shows its points as pins can turn it off)
and emits `locationSelected`; with `simulatorEnabled` a click only emits `explorerMoved` ("the
explorer is here"), and the simulator wins if a page turns on both. The map shows one world
(tiles do not repeat, panning stops at its edges), and every reported longitude is wrapped
into −180..180. The map draws `explorerPosition` as a round "ja" marker and draws nothing
while it is `null`; it never moves that marker on a click by itself. The README next to the
component has the full usage, in Serbian.

- A `MapZone` has geographic bounds, intensity from 0 to 1, optional `id` and optional
  `appearance` (`fill`, `outline`, `both`; default `both`). The shared accent token supplies
  its colour. Zones never fit or move the view. Clicking a zone with `id` emits only
  `zoneSelected`; without `id` it behaves like a map click. A pin with `id` wins where they
  overlap. `boundsChanged` reports the first visible bounds and each changed view after
  movement ends. `center` recentres the view on its point at zoom 14 or the current zoom if
  higher, after any fitting for pins, path, route or circle.
- `circle` is `{ center, radiusMeters }`: at most one circle, drawn exactly as given (the
  map computes nothing), redrawn when it changes, removed on `null`. While it is set, the
  view fits the whole circle together with the pins, the path and the route points. The
  circle is only a drawing: a click inside it is a click on the map, and pins inside it stay
  clickable.
- `route` is the points of a walking route, in order, separate from `path`. The map asks the
  public FOSSGIS walking OSRM server through `leaflet-routing-machine`'s router only when a new
  array arrives (never on pan or zoom), draws only the line (no library markers, dragging or
  directions panel), fits the view to the route points like the pins and the path, and emits
  `routeLengthKm` as the server's total length. With fewer than two points it calls nothing
  and emits `0`; on `null` it emits `null`, like `path`. On a
  failure the line disappears and `routeFailed` is emitted; the message is the page's. The
  old line stays until the new outcome, and an outcome for an older array is ignored.
- A `MapPin` may carry an `id` (`string`) set by the page. Clicking such a pin emits only
  `pinSelected` with that id: no location is selected, `explorerMoved` is not emitted, the
  "ja" marker does not move. A pin without an `id` behaves as before: its click is a click
  on the map. The page picks the item from the list it already read and shows it in a
  section on the same page, never in a dialog or a map popup.

The explorer position is one current position per explorer, kept by the server at
`/api/shared/positions/mine` and set and read only by the `explorer` role. `ExplorerPositioning`
in `shared/explorer-positioning/` is a plain command service: `move(coordinates)` saves
it. A module page that turns on the simulator wires it:

- It reads the position as `httpResource<CoordinatesDto | null>` on
  `/api/shared/positions/mine`. The server answers 204 with no body when the explorer has
  no position yet; the value is then `null`, which is not an error. The page passes
  `hasValue() ? value() : null` to `explorerPosition`.
- On `explorerMoved` it ignores the click while a `move` is pending, empties its error,
  `await move(coordinates)`, then reloads the resource, so the marker moves only after the
  server confirmed. On failure it sets the error with `serverMessage(failure, ...)` and the
  marker stays where it was.
- It shows the save error, or the read error from `serverMessage(resource.error(), ...)`,
  under the map.
- When its own module needs the position, the page reads it from the same resource and
  passes it to its module's endpoints. Proximity checks and what to do without a position
  belong to that module, never to the map or the service.

## Shared copy link and return after sign-in

`shared/copy-link/` holds `<app-copy-link />`, a button that copies the full address of the
current page and shows "Link copied" (or "Could not copy the link") for about two seconds. It
has no inputs or outputs; a page only places it. It reads the address through `DOCUMENT` and
writes it with `navigator.clipboard` itself, because both are outside the subset; no page or
module touches either. Its README has the usage, in Serbian.

The login and register pages accept a `returnUrl` query parameter, bound as a signal input.
After success they navigate there instead of the home page, and each carries it on its link to
the other. Only a path inside the application (starting with a single `/`) is accepted;
anything else goes home (`core/auth/return-url.ts`). A page that shows a guest its own "Log in"
or "Register" link passes its own path, built from its route parameters as plain text:
`routerLink="/login" [queryParams]="{ returnUrl: '/social/experiences/' + id() }"`.
