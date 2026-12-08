# AutoImportManager

Az **AutoImportManager** az *Üzleti alkalmazások fejlesztése* egyetemi kurzus féléves projektje. A webalkalmazás EU-n kívüli országokból (pl. Japán, USA, egyéb harmadik országok) történő gépjárműimportálást támogat átlátható, tételes költségkalkulációval, szerepkör-alapú megrendeléskezeléssel és XML vámadatlap-exporttal.

---

## Főbb funkciók

- **Autókatalógus és szűrés (`CarsController`):** Elérhető importjárművek böngészése, keresés márka/modell név alapján, szűrés származási országra és 30+ éves veterán (OT) státuszra.
- **Tételes importkalkulátor (`ImportCalculatorService`):**
  - Származási ország szerinti szállítási díj (**Japán:** 650 000 Ft, **USA:** 550 000 Ft, **Egyéb:** 350 000 Ft).
  - Életkor alapú vám- és ÁFA-számítás: 30 éves vagy idősebb járműveknél **veterán (OT) kedvezmény** (0% vám, 5% ÁFA a vám- és ÁFA-alapra); 30 évnél fiatalabb járműveknél **normál szabály** (10% vám, 27% ÁFA a vámolt alapra).
  - Fix 250 000 Ft honosítási és regisztrációs díj.
- **Felhasználókezelés és jogosultságok (`AccountController`):** Saját MVC-alapú regisztráció (`Customer` szerepkör), bejelentkezés fiókzárolással (5 sikertelen próba / 15 perc), `AutoValidateAntiforgeryTokenAttribute` CSRF-védelem és `LocalRedirect` Open Redirect védelem.
- **Megrendelés-kezelés és állapotgép (`OrdersController`, `OrderService`):**
  - Ügyfelek számára megrendelés indítása szerveroldali költség-újraszámítással és saját rendelések követése (`/Orders/MyOrders`).
  - Adminisztrátorok számára járművek CRUD kezelése, rendelések státusz szerinti szűrése, állapotléptetés az állapotgép szabályai szerint (`/Orders/Manage`), valamint letölthető XML vámadatlap (`/Orders/ExportXml/{id}`).

---

## Használt technológiák

| Réteg / Terület | Technológia |
|---|---|
| Keretrendszer | **.NET 10** (`net10.0`), **ASP.NET Core MVC** |
| Nézetek és UI | Szerveroldali **Razor (`.cshtml`)**, **Bootstrap 5**, jQuery Validation |
| Adatbázis és ORM | **SQLite** (`Data Source=autoimport.db`), **Entity Framework Core 10.0.15** (Code First migrációk) |
| Hitelesítés és RBAC | **ASP.NET Core Identity** (`Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.15`, `Admin` és `Customer` szerepkörök) |
| Adatexport | `System.Xml.Linq.XDocument` (UTF-8 XML vámadatlap) |
| Tesztelés | **xUnit** (`AutoImportManager.Tests`) |

---

## Telepítési és indítási útmutató

Az alábbi lépések a projekt gyökeréből (`AutoImportManager/`) futtatandók:

### 1. Előfeltételek
- [.NET 10 SDK](https://dotnet.microsoft.com/) (ellenőrzés: `dotnet --version`)

### 2. Helyi EF Core eszközök visszaállítása
A `dotnet-tools.json` tartalmazza a projekt helyi `dotnet-ef` eszközét:
```powershell
dotnet tool restore
```

### 3. Admin jelszó beállítása User Secrets segítségével
Az alkalmazás indításkor létrehozza az `admin@autoimport.hu` adminisztrátori fiókot a `Seed:AdminPassword` konfigurációs kulcsból (csak `Development` környezetben töltődik be automatikusan a User Secrets):
```powershell
dotnet user-secrets set "Seed:AdminPassword" "ErosAdminJelszo123!"
```
> **Jelszókövetelmény:** legalább 8 karakter, kisbetű, nagybetű, számjegy és speciális karakter.

### 4. Adatbázis létrehozása / migrációk futtatása
A projekt kétlépcsős Code First migrációt tartalmaz (`InitialCreate` és `AddIdentity`):
```powershell
dotnet tool run dotnet-ef database update
```

### 5. Alkalmazás indítása
```powershell
dotnet run
```
Az alkalmazás a `Properties/launchSettings.json` alapján alapértelmezetten az alábbi címeken érhető el:
- HTTP: `http://localhost:5062`
- HTTPS: `https://localhost:7157` (a `https` profillal: `dotnet run --launch-profile https`)

### 6. Egységtesztek futtatása
```powershell
dotnet test AutoImportManager.Tests
```

---

## Tesztelési belépési adatok és folyamat

### Adminisztrátori fiók (`Admin` szerepkör)
Az első indításkor az alkalmazás automatikusan létrehozza az `Admin` és `Customer` szerepköröket, valamint az alapértelmezett adminisztrátori fiókot:
- **E-mail cím:** `admin@autoimport.hu`
- **Jelszó:** a 3. lépésben beállított `Seed:AdminPassword` érték (pl. `ErosAdminJelszo123!`)
- **Elérhető admin funkciók:** `+ Új autó felvétele`, járművek szerkesztése/törlése (`/Cars`), összes megrendelés kezelése és státuszléptetés (`/Orders/Manage`), valamint XML vámadatlap letöltése (`/Orders/ExportXml/{id}`).

### Ügyfél fiók (`Customer` szerepkör)
1. Nyisd meg a **Regisztráció** (`/Account/Register`) oldalt a felső menüből.
2. Add meg a teljes nevet, egy érvényes e-mail címet és a jelszót (min. 8 karakter, kis-/nagybetű, szám, speciális karakter).
3. A sikeres regisztráció automatikusan hozzárendeli a fiókhoz a `Customer` szerepkört és bejelentkezteti a felhasználót.
4. Ezután az **Autókatalógus** (`/Cars`) bármelyik járművének adatlapján elindítható a megrendelés, amely a **Saját megrendeléseim** (`/Orders/MyOrders`) oldalon követhető nyomon.

---

## Részletes dokumentáció

A féléves beadáshoz készült tervezési, architektúra-, követelmény- és tesztelési dokumentáció itt érhető el:
- [Fejlesztői és tervezési dokumentáció](docs/DOKUMENTACIO.md)
