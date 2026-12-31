# Analiza performansi modula Payment

Merenje je rađeno nad commitom `61e1a787` i privremenom bazom sa izmišljenim podacima. Kod aplikacije nije menjan.

- [razgovor.md](razgovor.md): ceo razgovor sa nalazima i poređenjem rešenja.
- `rezultati/merenja.txt`: izmerena vremena, broj upita i broj redova po scenariju.
- `rezultati/planovi-ponuda-prodaja.txt`, `rezultati/planovi-korpa-posao.txt`: SQL i planovi izvršavanja (`auto_explain`). Istovetni planovi za izmenu korpe su izostavljeni.
- `skripte/seed.sql`: podaci za merenje.
- `skripte/Program.cs`, `skripte/Perf.csproj`: program koji meri aplikacione servise.
- `skripte/varijante.patch`: probne izmene za merenje, uključuju se promenljivama `SPLIT=1` i `VARIANT=1`. Nisu predlog produkcionog koda.

## Ponavljanje merenja

Radite u kopiji repozitorijuma na commitu `61e1a787`, ne u radnom direktorijumu. Iz korena kopije primenite `varijante.patch` (`git apply`), a `Perf.csproj` i `Program.cs` kopirajte u `backend/Perf/`. Zatim, u Bash-u iz `backend/Perf/`:

```
docker run -d --name payment-perf-db -e POSTGRES_PASSWORD=perf -e POSTGRES_DB=perf \
  -p 127.0.0.1:55999:5432 --shm-size=256m postgres:17-alpine -c shared_preload_libraries=auto_explain
dotnet build -c Release
dotnet run -c Release --no-build -- migrate
docker exec -i payment-perf-db psql -q -U postgres perf < <putanja do seed.sql>
dotnet run -c Release --no-build -- offer,cart
```

Ostale grupe su `purchase`, `group` i `jobs`. Komanda `compare` poredi rezultate dve varijante ponude, a `lostupdate` pokazuje izgubljenu izmenu korpe i trajno menja jednu probnu korpu. Na kraju uklonite kontejner: `docker rm -f -v payment-perf-db`.
