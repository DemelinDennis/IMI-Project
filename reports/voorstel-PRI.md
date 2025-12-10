# Boek Collectie

## Doel
Mijn doel is voor u eigen boeken collectie bij te houden in gemakkelijk formaat.  
Door er tegelijk data over te verzamelen kan het verwerkt worden in schema's en niet manueel zoeken als je het gewilde boek hebt.

## API
Controllers: AUTHORS, CATEGORIES, BOOKS, USERS.  
Allemaal mijn hun eigen CRUD en subtakken om specifieke data op te vragen.  
Responses en Requests DTO's

## WPF
Voor mijn WPF endpoint ga ik consentreren op /Users  
Dit voor een soort user management systeem.

## Endpoints

Methode | Endpoint | Beschrijving
------------ | ------------- | -------------
GET | /api/Authors | Lijst van alle auteurs
GET | /api/Authors/{Id} | Geeft een auteur van specifiek ID
PUT | /api/Authors/{Id} | Auteur bewerken
POST | /api/Authors | Auteur toevoegen
DELETE | /api/Authors/{Id} | Verwijderen van een auteur
  
   
 Methode | Endpoint | Beschrijving
------------ | ------------- | -------------
GET | /api/Categories | Lijst van alle categorieën
GET | /api/Categories/{Id} | Geeft een categorie van specifiek ID
PUT | /api/Categories/{Id} | Een categorie bewerken
POST | /api/Categories | Een categorie toevoegen
DELETE | /api/Categories/{Id} | Verwijderen van een categorie
  
  
 Methode | Endpoint | Beschrijving
------------ | ------------- | -------------
GET | /api/Books | Lijst van alle boeken
GET | /api/Books/{Id} | Geeft een boek van specifiek ID
GET | /api/Books/Category/{Id} | Lijst van boeken van bepaald categorie
PUT | /api/Books/{Id} | een boek bewerken
POST | /api/Books | Een boek toevoegen
DELETE | /api/Books/{Id} | Verwijderen van een boek
  
  
 Methode | Endpoint | Beschrijving
------------ | ------------- | -------------
GET | /api/Users | Lijst van alle gebruikers accounts
GET | /api/Users/{Id} | Geeft een gebruikers account van specifiek ID
PUT | /api/Users/{Id} | Een gebruikers account bewerken
POST | /api/Users | Een gebruikers account toevoegen
DELETE | /api/Users/{Id} | Verwijderen van een gebruikers account

## Identity
Het verschil tussen Gebruiker en Admin zal met identity met JWT bekeken worden zodat er admin exclusive pagina(s) zijn.  
De JWT wordt bij login gegeven als er nog geen account is zal men moeten registreren.

## Swagger
Swagger zal meteen worden geimplementeerd worden voor debuggen van API calls gemakkelijker te maken en voor een vlotte instap op de API voor nieuwe mensen.

## VUE.JS
VUE.JS pagina's:
1. Login Page
2. Registration Page
3. Mijn Boeken Pagina
    - Pagination dat er 10 items max worden getoond
4. Admin CRUD Page
5. User CRUD Page
6. Mijn Account
    - [Externe API](https://waifu.pics/docs) om random [profiel foto](https://github.com/howest-gp-imi/st-2122-1-S3-project-DennisDemelin/blob/dev/reports/Wireframes/MyAccountPage.png) te geven. [Voorbeeld:](https://api.waifu.pics/sfw/waifu)  
## ERD
![ERD SCHEMA](ERD.png)
