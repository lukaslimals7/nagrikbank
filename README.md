# nagrikbank

An intentionally vulnerable ASP.NET Core banking app, built as a lab target for
penetration testing, secure code review, and CTF practice. If you are looking for
a safe way to learn how real banking flaws look, this is it.

This is a fork/continuation of the public Nagarik Bank CTF target (Gytis Barzdukas),
with local modifications by Lukas Lima.

> **WARNING: this application is vulnerable by design.** It ships with SQL injection,
> broken access control, insecure cookies, path traversal, XSS, insecure deserialization-style
> flows, and more, so that they can be practised against. Do not deploy it to the public
> internet, do not expose it to untrusted networks, and do not use it with real data.
> Run it locally or in an isolated VM/container, and only on systems you own or are
> authorised to test.

## What's inside

- `src/NagarikBank` - main ASP.NET Core app (MVC + Web API, Identity-style auth, MSSQL)
- `src/StoreAPI` - separate store API that the bank talks to
- `docker-compose.yml` - spins up the app, the store API, and MSSQL
- `LICENSE` - MIT

## Stack

.NET (ASP.NET Core) + C# + Microsoft SQL Server, containerised with Docker Compose.

## Run it

Prerequisites: Docker with the Compose plugin.

```sh
docker compose -f docker-compose.yml up -d --build
```

The bank UI listens on port `1911`, the store API on `1338`, and MSSQL on `1433`.

Stop it with:

```sh
docker compose -f docker-compose.yml down
```

To rebuild after source changes:

```sh
docker compose -f docker-compose.yml build
docker compose -f docker-compose.yml up -d
```

### Default credentials

```
admin@nagrikbank.app / admin
```

Seeded customer password is `test1`. Change or remove these before using the app anywhere
other than a throwaway local environment.

## Troubleshooting: database and Docker errors

Sometimes the web lab, the SQL container, or Docker itself throws an error, often with a
database-related message. That is usually a stale or corrupted database volume from an
earlier run, not a bug in the application.

### Quick fix: reset the database and rebuild

1. Stop the stack:

   ```sh
   docker compose -f docker-compose.yml down
   ```

2. Delete the local database folder. The compose file mounts it at `./data` for the
   MSSQL container:

   ```sh
   rm -rf data
   ```

3. Rebuild and start:

   ```sh
   docker compose -f docker-compose.yml up -d --build
   ```

   The database is recreated and the seed runs again on startup. If you also want clean
   logs, remove `logs/` the same way.

### Full reset

The steps above are the full reset. `docker compose -f docker-compose.yml down -v` also
removes named volumes, but `./data` is a bind mount, so deleting that folder is what
actually resets the database.

Wiping `./data` removes the seeded accounts and balances, so sign in again with the
default credentials (`admin@nagrikbank.app` / `admin`, customer password `test1`). If you
changed them, update the seed settings first.

If the error survives a reset, check that the `mssql` container is healthy with
`docker compose ps` and that port 1433 is not already in use by another SQL instance.
If you run a MySQL-based variant instead, delete its own data directory in the same way.

## What you can practise

The app ships with a CTF mode that tags challenges (disabled by default in
`docker-compose.yml`, enabled via `AppSettings:Ctf:*` when you want the helper/export
features). Typical bug classes in the target include:

- SQL injection (search, transaction upload, portal search)
- Broken access control / missing authentication on API endpoints
- Privilege escalation via cookie or model tampering
- Cross-site scripting (stored and reflected)
- Path traversal / arbitrary file read
- Insecure file upload
- Sensitive data exposure (balances, profiles, store data)
- XXE, reDoS, weak password handling, and enumeration
- Business logic flaws (free credit / negative amounts)

Use your usual tooling: Burp Suite, sqlmap, ffuf/gobuster, jwt/crypto inspection,
and a browser. Treat every finding as a lab finding.

## Layout

```
docker-compose.yml       app + store API + MSSQL
src/NagarikBank/         main web app (MVC, API, auth, DAL, CTF helpers)
src/StoreAPI/            standalone store service
```

## Documentation

- [Technical build and vulnerability guide](docs/TECHNICAL_GUIDE.md) — architecture, every
  planted flaw, exploit paths, CTF instrumentation, configuration matrix, and fixes.
- [AGENTS.md](AGENTS.md) — reusable playbook for building and extending vulnerable labs.

## Notes

- `README.org` is the original org-mode notes; `README.md` is the one GitHub renders.
- Logs and local database files are git-ignored (`logs/`, `data/`).
- No real customer data is included. Images and sample documents are placeholders.