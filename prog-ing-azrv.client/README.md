# AZRV frontend

## Pokretanje testova

Iz mape `prog-ing-azrv.client` pokreni sljedeće naredbe uz Node.js 22.13+ ili 24 LTS.

```sh
npm ci
npm test
```

Instalaciju ponovi kad se promijeni `package-lock.json`. Za pojedinu datoteku koristi npr. `npm test -- Profile.test.jsx`. Imena svih scenarija možeš vidjeti uz `npm test -- --reporter=verbose`.

Vitest pokreće React komponente u okruženju jsdom. React Testing Library provjerava što korisnik može vidjeti i učiniti. Pomoćna funkcija `mockApi` zamjenjuje `fetch` u testovima pa se ne pokreću .NET, baza ni Docker. Testovi imaju zasebnu konfiguraciju `vitest.config.js` i ne traže razvojni HTTPS certifikat.

| Datoteka u `src/test` | Što se provjerava |
| --- | --- |
| `Profile.test.jsx` | Prikaz profila i prijatelja, opis, liste želja i ponude, pristup administratorskom sučelju, odjava i istek prijave |
| `AdminSkills.test.jsx` | Dodavanje i brisanje vještina i kategorija, validacija, odustajanje i zabrana pristupa |
| `RequestMeetingButton.test.jsx` | Vlastiti i tuđi oglas, slanje zahtjeva, dvostruki klik i pogreške |
| `MeetingRequestsPage.test.jsx` | Primljeni i poslani zahtjevi, prihvaćanje, odbijanje i osvježavanje statusa |
| `AdminUsersPage.test.jsx` | Admin pregled korisnika: statistika, vještine s razinom, opis, pretraga, pogreška pristupa i gumbi u zaglavlju |
| `ReviewPage.test.jsx` | Moji termini: završavanje termina, forma za ocjenu, slanje recenzije, sukob 409 i pogreške |
| `UserReviewsPage.test.jsx` | Recenzije korisnika: prosjek, prazna lista, sortiranje i pogreška dohvata |
| `reviewUtils.test.js` | Unit testovi za Adapter (`reviewAdapter`) i Strategy (`reviewSorts`) |

## React + Vite

This template provides a minimal setup to get React working in Vite with HMR and some ESLint rules.

Currently, two official plugins are available:

- [@vitejs/plugin-react](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react) uses [Oxc](https://oxc.rs)
- [@vitejs/plugin-react-swc](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react-swc) uses [SWC](https://swc.rs/)

## React Compiler

The React Compiler is not enabled on this template because of its impact on dev & build performances. To add it, see [this documentation](https://react.dev/learn/react-compiler/installation).

## Expanding the ESLint configuration

If you are developing a production application, we recommend using TypeScript with type-aware lint rules enabled. Check out the [TS template](https://github.com/vitejs/vite/tree/main/packages/create-vite/template-react-ts) for information on how to integrate TypeScript and [`typescript-eslint`](https://typescript-eslint.io) in your project.
