# CSX → CRX → SO2 real-time pipeline (ASP.NET Web API)

- Consume CSX "add phone number" via REST (Basic Auth using LDAP creds).
- Validate and record BusinessLogs only (audit) in schema crx_data.
- Forward to SO2 via DataPower SOAP (retries, structured errors).
- LDAP authentication with JWT for protected endpoints.
- Technical logs to JSON file; ship to Kibana.

## Configure CSX REST
- appsettings.json:
  - Csx.BaseUrl: https://csx.vendor.example/api/
  - Csx.Username / Csx.Password: LDAP credentials.
- CsxClient adds `Authorization: Basic <base64(user:pass)>` and `Accept: application/json`.

## Run
1. dotnet restore src/Web/Web.csproj
2. dotnet tool install --global dotnet-ef
3. dotnet ef migrations add InitialCreate --project src/Web
4. dotnet ef database update --project src/Web
5. dotnet run --project src/Web
6. POST /api/auth/login -> get JWT
7. POST /api/phone-operations with JWT

## Notes
- Replace LdapAuthService with real bind/search logic.
- Adapt So2Dispatcher for your DataPower policies (MTLS, WS-Security, real response parsing).
- Store secrets in a vault; never commit real credentials.
