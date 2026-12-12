# Cilj sprinta 1
Uspostaviti slojevite backend arhitekturu (kontroler -> servis -> repo -> DBContext), implementirati autentifikaciju i autorizaciju korisnika te isporučiti prvi upotrebljivi korisnički tok: registracija, prijava i stranica pregleda profila

# Cilj sprinta 2 
Omogućiti korisnicima dodavanje novih vještina u profile, omogućiti adminu dodavanje novih vještina i kategorija vještina za korisnike, omogućiti adminu pregled svih korisnika i njihovih vještina, omogućiti korisnicima pregled postojećih oglasa

# Cilj sprinta 3
Korisnicima omogućiti stvaranje rezervacija na postojećim oglasima, stvaranje oglasa sa vlastitim vještinama, pisanje recenzija nakon odrađenog termina
Developerima omogućiti jednostavno pokretanje aplikacije kao containere uz Docker 

## Definition of Ready

Svaka stavka iz backloga spremna je kad:

1. Ima opis
 - ukoliko je korisnička priča napisana je u formatu "Kao x želim y kako bih z"

2. Acceptance criteria napisan uz svaku korisničku priču

3. Subtaskovi ne traju više od 8 sati

4. Work item nema više od 13 story pointova 
- ukoliko ima potrebno ga je razlomiti na manje dijelove 

5. UI komponente imaju prototip u Figmi koji je odobren od strane svih u timu 

## Definition of Done 

Svaka stavka iz backloga je gotova kad:

### Kod 

1. Implementiran i spojen na main granu kroz pull request koji je pregledala barem 1 osoba iz tima 

2. Build prolazi bez greške i novih upozorenja 

3. Uklonjeni su komentari, pomoćni nepotreban kod i ostale smetnje iz koda 

### Arhitektura

1. Krajnje API točke vraćaju DTO objekte, nikada model klase

2. Komunikacija ide: kontroler -> servis -> repository ->  context

3. Svaki servis ima svoj interface te je registriran

4. Svaki repository ima svoj interface te je registriran


### Sigurnost 

1. Svi definirani endpointovi imaju [Authorize] kako bi se spriječio neovlašteni pristup

2. Korisnikov unos se validira te mu se prikazuju korisne poruke kao objašnjenje 

3. Lozinke se pohranjuju isključivo putem ASP.NET Identityja (hashirane), nikad kao plain text

### Testiranje 

1. Definirani tok za sprint je testiran od strane nekoga u timu 

### Dokumentacija 

1. README objašnjava pokretanje aplikacije tako da svi članovi tima mogu to pokrenuti na svojim mašinama 

2. Popis endpointova nalazi se u README

