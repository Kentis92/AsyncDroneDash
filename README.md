# Async Drone Dash

Dette prosjektet er en konsollapplikasjon som simulerer leveringsdroner som kjører samtidig, og viser tre ulike måter å håndtere asynkron programmering i C#.


# Hvordan kjøre prosjektet

Kjør fra prosjektmappen:

`dotnet run --project .\AsyncDroneDash\AsyncDroneDash.csproj`

dotnet run alene vet ikke hvilket prosjekt som skal startes, derfor må vi spesifisere .csproj-filen.


# Menyvalg (hvorfor vi har 1, 2 og 3)

Vi har tre valg i programmet fordi prosjektet viser tre ulike modeller for asynkron programmering i C#.

Hver del løser samme problem (flere droner som flyr samtidig), men på forskjellige måter.


# 1 - Del A (Thread + Join)

Denne delen viser den mest grunnleggende modellen.

- Bruker Thread til å starte hver drone
- Hver drone kjører uavhengig
- Join() brukes for å vente til alle er ferdige
- Viser manuell kontroll over tråder og synkronisering

Dette viser hvordan ekte OS-tråder fungerer og hvorfor koordinering er nødvendig.


# 2 - Del B (Task + TaskCompletionSource)

Denne delen bruker Task-baserte operasjoner.

- Bruker Task i stedet for direkte bruk av tråder
- TaskCompletionSource brukes for å signalisere ferdig eller feil
- Task.WhenAll brukes for å vente på alle droner
- Gir mer struktur enn Thread-modellen

Dette viser hvordan Tasks gir bedre abstraksjon, men fortsatt krever eksplisitt kontroll.


# 3 - Del C (async/await)

Dette er den moderne standarden i C#.

- Bruker async/await
- Task.Delay brukes i stedet for Thread.Sleep
- Task.WhenAll brukes for koordinering
- Koden blir enklere og mer lesbar

Dette viser hvordan async/await fjerner mye kompleksitet og er standard i moderne .NET.

# Kort oppsummert

1 = lavnivå tråder (manuell kontroll)  
2 = Task med eksplisitt kontroll over ferdig/feil  
3 = moderne async/await (mest lesbart og anbefalt)