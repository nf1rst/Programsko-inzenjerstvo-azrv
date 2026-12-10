# Azrv - Aplikacija za razmjenu vještina

## Start aplikacije

1. Otvaranje u Visual Studio 2026 (!projekt je u dotnet 10 tako da neće radit u Visual Studio 2022!)
2. Posavljanje prog-ing-arzv.Server kao starup project
3. Unutar prog-ing-azrv.Server u folderu Data napravit ponovno folder Database (iako već jedan skriveno postoji - izbriši ga i napravi ponovno pod istim imenom)
4. cd u prog-ing-arrv.Server
5. `dotnet ef database update`
6. Pokreni aplikaciju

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
| POST   | api/advertisement/create | User, Admin | Stvaranje oglasa                                               |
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
| GET    | api/meeting/sent                  | User, Admin | Vraća sve poslane zahtjeve trenutno ulogiranog korisnika                        |
| GET    | api/meeting/received              | User, Admin | Vraća sve zahtjeve koji su trenutno ulogiranom korisniku poslani kao primatelju |
| POST   | api/meeting/request               | User, Admin | Stvara zahtjev za meeting, odobrava ga vlasnik oglasa                           |
| POST   | api/meeting/requests/{id}/accept  | User, Admin | Prihvaćanje poslanog zahtjeva                                                   |
| POST   | api/meeting/requests/{id}/decline | User, Admin | Odbijanje poslanog zahtjeva                                                     |
| GET    | api/meeting/mine                  | User, Admin | Potvrđeni meetings of trenutno ulogiranog korisnika                             |

## 8. Meeting Review Controller

| Metoda | Endpoint                          | Authorize   | Opis                                                                            |
| ------ | --------------------------------- | ----------- | ------------------------------------------------------------------------------- |
| GET    | api/meetingReview/all             | User, Admin |  Vraća sve recenzije u sustavu                       |
| GET    | api/meetingReview/{id}              | User, Admin | Vraća recenziju po ID oznaci |
| POST   | api/meetingReview/create               | User, Admin | Kreira novu recenziju za Meeting                          |
| DELETE   | api/meetingReview/delete  | User, Admin | Brisanje recenzije po ID oznaci                                               |
