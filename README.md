# Azrv - Aplikacija za razmjenu vještina

## Start aplikacije

Oba načina pokretanja aplikacije koriste istu bazu podataka unutar prog-ing-azrv.Server/Data direktorija

Dodatno mijenjanje varijabli unutar aplikacije nije potrebno - aplikacija sama prepoznaje nalazi li se u containeru ili ne

#### Container start

Aplikacija se od sada može pokrenuti uz Docker

Sastoji se od 2 containera:

- frontend: http://localhost:5173
- backend: http://localhost:8000

1. Navigacija u root projekta
2. Aktivacija Docker Enginea
3. `docker compose up --build`

#### Lokalni ručni start 

1. Otvaranje u Visual Studio 2026 (!projekt je u dotnet 10 tako da neće raditi u Visual Studio 2022!)
2. Posavljanje prog-ing-arzv.Server kao startup project
3. Pokretanje aplikacije

## Endpointovi dokumentacija

Endpointovi

- Authentication endpointovi - /api/auth/\*
  - register, logout, login, ...

(Puna lista Identity endpointova nalazi se na linku: https://andrewlock.net/exploring-the-dotnet-8-preview-introducing-the-identity-api-endpoints/)

- Controller endpointovi - /api/[controller]/\*

### 1. Skill Controller

| Metoda | Endpoint              | Authorize   | Opis                            |
| ------ | --------------------- | ----------- | ------------------------------- |
| GET    | api/skill/all         | User, Admin | Vraća sve vještine u aplikaciji |
| POST   | api/skill/create      | Admin       | Insert nove vještine            |
| DELETE | api/skill/delete/{id} | Admin       | Brisanje postojeće vještine     |

### 2. Admin Contoller

| Metoda | Endpoint        | Authorize | Opis                                                        |
| ------ | --------------- | --------- | ----------------------------------------------------------- |
| GET    | api/admin/users | Admin     | Vraća sve korisnike u aplikaciji te listu njihovih vještina |

### 3. Advertisement Controller

| Metoda | Endpoint                 | Authorize   | Opis                                                           |
| ------ | ------------------------ | ----------- | -------------------------------------------------------------- |
| GET    | api/advertisement/active | User, Admin | Vraća sve aktivne oglase sortirane padajuće po datumu nastanka |
| GET    | api/advertisement/search | User, Admin | Vraća sve aktivne oglase po skillId i mode                     |
| GET    | api/advertisement/{id}   | User, Admin | Vraća detalje jednog oglasa po id-u (404 ako ne postoji)       |
| GET    | api/advertisement/create-options | User, Admin | Vještine iz moje liste ponude i lokacije za formu novog oglasa |
| POST   | api/advertisement/create | User, Admin | Stvaranje oglasa za vještinu iz vlastite liste ponude (korisnik se uzima iz prijave, `userId` iz tijela se ignorira) |                                              |
| DELETE | api/advertisement/delete | User, Admin | Brisanje oglasa                                                |

### 4. SkillCategory Controller

| Metoda | Endpoint                 | Authorize   | Opis                                |
| ------ | ------------------------ | ----------- | ----------------------------------- |
| GET    | api/skillCategory/all    | User, Admin | Vraća sve kategorija vještina       |
| POST   | api/skillCategory/create | Admin       | Stvaranje novih kategorija vještina |
| PUT    | api/skillCategory/update | Admin       | Update kategorije vještina          |
| DELETE | api/skillCategory/delete | Admin       | Brisanje kategorija vještina        |

### 5. Skill Controller

| Metoda | Endpoint         | Authorize   | Opis                     |
| ------ | ---------------- | ----------- | ------------------------ |
| GET    | api/skill/all    | User, Admin | Vraća sve vještine       |
| POST   | api/skill/create | Admin       | Stvaranje novih vještina |
| PUT    | api/skill/update | Admin       | Update vještine          |
| DELETE | api/skill/delete | Admin       | Brisanje vještine        |

### 6. UserSkill Controller

| Metoda | Endpoint             | Authorize   | Opis                                             |
| ------ | -------------------- | ----------- | ------------------------------------------------ |
| GET    | api/userSkill/mine   | User, Admin | Vraća sve vještine vezane uz određenog korisnika |
| POST   | api/userSkill/create | User, Admin | Dodavanje vještina u profil korisnika            |
| PUT    | api/skill/update     | Admin       | Update vještine                                  |
| DELETE | api/skill/{id}       | User, Admin | Brisanje vještina iz profila korisnika           |

## 7. Location Controller

| Metoda | Endpoint            | Authorize   | Opis                              |
| ------ | ------------------- | ----------- | --------------------------------- |
| GET    | api/location/all    | User, Admin | Vraća sve dostupne lokacije       |
| POST   | api/location/create | User, Admin | Stvaranje nove lokacije           |
| GET    | api/location/{id}   | User, Admin | Dohvat lokacije po ID vrijednosti |
| DELETE | api/skill/delete    | User, Admin | Brisanje lokacije                 |
| PUT    | api/skill/update    | User, Admin | Update lokacije                   |

## 8. Meeting Controller

| Metoda | Endpoint                          | Authorize   | Opis                                                                            |
| ------ | --------------------------------- | ----------- | ------------------------------------------------------------------------------- |
| GET    | api/meeting/requests/sent                  | User, Admin | Vraća sve poslane zahtjeve trenutno ulogiranog korisnika                        |
| GET    | api/meeting/requests/received              | User, Admin | Vraća sve zahtjeve koji su trenutno ulogiranom korisniku poslani kao primatelju |
| POST   | api/meeting/request               | User, Admin | Stvara zahtjev za meeting, odobrava ga vlasnik oglasa                           |
| POST   | api/meeting/requests/{id}/accept  | User, Admin | Prihvaćanje poslanog zahtjeva                                                   |
| POST   | api/meeting/requests/{id}/decline | User, Admin | Odbijanje poslanog zahtjeva                                                     |
| GET    | api/meeting/mine                  | User, Admin | Potvrđeni meetings of trenutno ulogiranog korisnika                             |
| POST    | api/meeting/{id}/finish                  | User, Admin | Označava meeting kao završen (bilo koji user koji je sudjelovao u meetingu)                             |

## 8. Meeting Review Controller

| Metoda | Endpoint                          | Authorize   | Opis                                                                            |
| ------ | --------------------------------- | ----------- | ------------------------------------------------------------------------------- |
| GET    | api/meetingReview/about/{userId}             | User, Admin |  Vraća informacije o recenziji za pregled u profilu                     |
| GET    | api/meetingReview/all              | Admin | Vraća sve recenzije |
| POST   | api/meetingReview/create               | User, Admin | Kreira novu recenziju za Meeting                          |
| GET   | api/meetingReview/{id}  | User, Admin | Dohvaćanje recenzije po ID oznaci                                               |
| DELETE   | api/meetingReview/{id}  | User, Admin | Brisanje recenzije po ID oznaci                                               |

## 8. Dashboard Controller

| Metoda | Endpoint                          | Authorize   | Opis                                                                            |
| ------ | --------------------------------- | ----------- | ------------------------------------------------------------------------------- |
| GET    | api/dashboard/{userId}             |  Admin |  Vraća korisnikov profil, poslane i dobivene requestove te listu dogovora(meetings)                       |

## Oblikovni obrasci – recenzije korisnika (Bartol, SCRUM-43)

| Kategorija | Obrazac | Datoteka | Problem | Zašto baš taj obrazac |
| ---------- | ------- | -------- | ------- | --------------------- |
| Kreacijski | Singleton | `prog-ing-azrv.client/src/services/reviewService.js` | Više dijelova aplikacije (forma za recenziju i pregled recenzija) treba isti pristup API-ju za recenzije. | JS modul se učita samo jednom, pa cijela aplikacija koristi jednu instancu `reviewService` s jednom točkom pristupa. |
| Strukturni | Adapter | `prog-ing-azrv.client/src/utils/reviewAdapter.js` | Backend vraća `MeetingReviewDTO` (ocjena kao broj, datum kao ISO string, opis može biti `null`), a UI treba zvjezdice, hrvatski datum i tekst. | Prevodi sučelje backenda u oblik koji komponenta očekuje, bez mijenjanja backenda ili komponente. |
| Ponašajni | Strategy | `prog-ing-azrv.client/src/utils/reviewSorts.js` | Recenzije se sortiraju na više načina (najnovije, najbolja, najlošija ocjena), a korisnik bira u runtimeu. | Svaki način sortiranja je zamjenjiva strategija; nova strategija je novi unos u `REVIEW_SORTS`, a `UserReviewsPage` se ne mijenja. |
## Oblikovni obrasci (objava oglasa)

Backend je u C#-u. Svaki obrazac ima: klasu, problem koji rješava i zašto baš taj obrazac.

### Builder (kreacijski): `Implementations/Services/Builder/AdvertisementBuilder.cs`

- **Problem:** oglas ima više polja (vještina, način razmjene, lokacija, opis) i pravila među njima (način razmjene mora biti valjan, lokacija obavezna, opis najviše 500 znakova). Prije su se polja slagala inline u servisu, bez provjere.
- **Zašto Builder:** `Build()` provjeri pravila prije nego objekt nastane, a koraci su imenovani (`For(...).WithMode(...).AtLocation(...)`). Obavezna vještina ide u konstruktor, ostalo ima zadane vrijednosti. Koristi ga `AdvertisementService.CreateAdAsync`.

### Facade (strukturni): `Implementations/Services/Facade/AdPublishingFacade.cs`

- **Problem:** forma "Novi oglas" treba ponuđene vještine korisnika, lokacije i objavu oglasa, a to su tri različita servisa. Kontroler i klijent ne bi smjeli znati taj redoslijed.
- **Zašto Facade:** `IAdPublishingFacade` nudi dvije metode (`GetCreateOptionsAsync`, `PublishAsync`) i samo orkestrira `IUserSkillService`, `ILocationService` i `IAdvertisementService`. Dodatno osigurava da se oglas uvijek objavljuje u ime prijavljenog korisnika. Servisi ostaju dostupni za drugu uporabu.

### Chain of Responsibility (ponašajni): `Implementations/Services/Rules/*`

- **Problem:** uvjeti za objavu (vještina je iz liste ponude, lokacija postoji) zahtijevaju upite na bazu i rasli bi kao niz if-ova u servisu.
- **Zašto lanac pravila:** svako pravilo je klasa koja implementira `IAdPublishingRule` i baci iznimku ako ne prolazi; prvo koje odbije zaustavlja lanac. Servis prolazi kroz njih redom registracije u `ServiceRegistrationExtension`. Novo pravilo je nova klasa i jedna registracija, bez izmjene servisa. Ovo je varijanta lanca u obliku DI popisa (kao validatori ili middleware).