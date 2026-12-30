# UserTaskApi w Docker Compose

Wymagany jest Docker Desktop z Docker Compose.

Uruchomienie z katalogu projektu:

```powershell
docker compose up --build
```

API będzie dostępne pod adresem:

- Swagger: http://localhost:8080/swagger
- Health check: http://localhost:8080/health
- SQL Server: `localhost,1433`

Przy pierwszym uruchomieniu API czeka na gotowość SQL Servera i automatycznie aplikuje migracje EF Core. Dane bazy są przechowywane w wolumenie `usertaskapi-sql-data`.

Hasło SQL Servera i klucz JWT można ustawić przed uruchomieniem przez zmienne `MSSQL_SA_PASSWORD` i `JWT_KEY`. Domyślne wartości w Compose są przeznaczone wyłącznie do lokalnego uruchamiania.

Zatrzymanie usług:

```powershell
docker compose down
```
