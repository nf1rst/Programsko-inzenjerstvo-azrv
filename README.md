# Naslov 
Azrv - Aplikacija za razmjenu vještina

## Start aplikacije 

1. Otvaranje u Visual Studio 2026 (!projekt je u dotnet 10 tako da neće radit u Visual Studio 2022!)
2. Posavljanje prog-ing-arzv.Server kao starup project
3. Unutar prog-ing-azrv.Server u folderu Data napravit ponovno folder Database (iako već jedan skriveno postoji - izbriši ga i napravi ponovno pod istim imenom)
4. cd u prog-ing-arrv.Server 
5. `dotnet ef database update`
6. Pokreni aplikaciju

## Endpointovi dokumentacija 

Endpointovi 

* Authentication endpointovi - /api/auth/*
    - register, logout, login, ...

(Puna lista Identity endpointova nalazi se na linku: https://andrewlock.net/exploring-the-dotnet-8-preview-introducing-the-identity-api-endpoints/)

* Controller endpointovi - /api/[controller]/*

1. Skill Controller

| Metoda  | Endpoint |  Authorize    | Opis
|-------|-----|-------|-------| 
| GET | api/skill/all  | User, Admin | Vraća sve vještine u aplikaciji |
| POST   | api/skill/admin  |  Admin | Insert nove vještine |
| DELETE|api/skill/admin/{id} | Admin | Brisanje postojeće vještine |

2. Admin Contoller

| Metoda  | Endpoint |  Authorize    | Opis
|-------|-----|-------|-------| 
| GET | api/admin/users  |  Admin | Vraća sve korisnike u aplikaciji  te listu njihovih vještina|
