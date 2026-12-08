# AutoImportManager – Tervezési és Fejlesztői Dokumentáció

> **Tantárgy:** Üzleti alkalmazások fejlesztése  
> **Technológiai stack:** .NET 10, ASP.NET Core MVC (Razor + Bootstrap 5), Entity Framework Core, SQLite, ASP.NET Core Identity, xUnit

---

## 1. Üzleti igény és Product Vision

### 1.1. Üzleti probléma
Az Európai Unión kívüli országokból (különösen Japánból, az Egyesült Államokból és az Egyesült Királyságból) történő személygépjármű-import összetett pénzügyi és adminisztratív folyamat. A külföldi vételáron felül az importálót tengeri/konténeres szállítási díj, vámtétel, általános forgalmi adó (ÁFA) és magyarországi honosítási/regisztrációs költség terheli. Különleges üzleti szabály vonatkozik a legalább **30 éves (veterán / OT) járművekre**, amelyek vámmentesen és kedvezményes (5%-os) ÁFA-kulccsal hozhatók be.

Egységes szoftveres támogatás nélkül:
- az ügyfelek nem látják előre a teljes, forintosított bekerülési költséget és a veterán kedvezmény hatását;
- a megrendelések nyomon követése átláthatatlan, és manuális egyeztetést igényel;
- a vámdokumentációhoz szükséges adatok kinyerése hibalehetőségekkel terhelt.

### 1.2. Product Vision
Az **AutoImportManager** egy szerveroldali ASP.NET Core MVC üzleti webalkalmazás, amely egy helyen biztosítja:
1. az EU-n kívülről importálható járművek szűrhető katalógusát és a determinisztikus, tételes importköltség-kalkulációt;
2. a hitelesített ügyfelek számára a kalkulált feltételek melletti megrendelésleadást (szerveroldali újraszámítással);
3. az importőr adminisztrátor számára a járműflotta karbantartását, a szigorú állapotgép mentén működő rendeléskezelést és a szabványos XML vámadatlap-exportot.

### 1.3. Érintettek (Stakeholderek)

| Szereplő | Szerepkör a rendszerben | Fő célok és feladatok |
|---|---|---|
| **Érdeklődő / Ügyfél** | Látogató / `Customer` | Katalógus böngészése és szűrése, költségkalkuláció megtekintése, regisztráció/belépés, megrendelés indítása, saját rendelések állapotának követése. |
| **Importőr / Adminisztrátor** | `Admin` | Elérhető járművek felvétele, szerkesztése és törlése, beérkezett rendelések szűrése és állapotléptetése, XML vámadatlap letöltése. |
| **Vámügyintéző** *(külső érintett)* | Rendszeren kívüli fogyasztó | Az Admin által exportált `vam_adatlap_{id}.xml` fájl feldolgozása a vámkezelési eljárás során. |

---

## 2. Követelmények és User Story-k

### 2.1. Funkcionális követelmények

| Azonosító | Követelmény megnevezése | Részletes leírás |
|---|---|---|
| `REQ-F-01` | Autókatalógus és szűrés | A rendszer jelenítse meg az elérhető járműveket (`IsAvailable == true`), és tegye lehetővé a szűrést márka/modell szövegrészletre, származási országra és veterán (30+ év) státuszra (`CarsController.Index`). |
| `REQ-F-02` | Tételes importköltség-kalkuláció | A rendszer számolja ki a szállítási díjat származási ország szerint (Japán: 650 000 Ft, USA: 550 000 Ft, egyéb: 350 000 Ft), a vám- és ÁFA-alapot (alapár + szállítás), a fix 250 000 Ft regisztrációs díjat és a teljes becsült költséget (`ImportCalculatorService`). |
| `REQ-F-03` | Veterán (OT) vámkedvezmény | Ha a jármű kora eléri vagy meghaladja a 30 évet, a vám 0 Ft, az ÁFA pedig a vám- és ÁFA-alap 5%-a; 30 év alatt a vám 10%, az ÁFA pedig az `(alap + vám)` összeg 27%-a (`Math.Round(..., 0)`). |
| `REQ-F-04` | Saját MVC hitelesítés és szerepkörök | A rendszer biztosítson saját `AccountController` és Razor nézetek segítségével regisztrációt (`Customer` szerepkörrel), bejelentkezést, kijelentkezést és jogosultságmegtagadási oldalt. |
| `REQ-F-05` | Megrendelés indítása | Bejelentkezett felhasználó a jármű adatlapjáról megrendelést adhasson le; a backend ellenőrizze a jármű elérhetőségét és számolja újra az árakat az `IImportCalculatorService` segítségével (`OrdersController.Create`). |
| `REQ-F-06` | Saját megrendelések listázása | A bejelentkezett ügyfél kizárólag a saját megrendeléseit tekinthesse meg tételes költségbontással és aktuális státusszal (`OrdersController.MyOrders`). |
| `REQ-F-07` | Adminisztrátori járműkezelés (CRUD) | Az `Admin` szerepkörű felhasználó vehessen fel új járműveket, módosíthassa meglévők adatait, illetve törölhesse azokat, amennyiben még nem tartozik hozzájuk megrendelés (`CarsController.Create/Edit/Delete`). |
| `REQ-F-08` | Adminisztrátori megrendelés-kezelés és állapotgép | Az `Admin` lássa az összes megrendelést, szűrhesse állapot szerint, és csak érvényes állapotátmeneteket hajthasson végre (`OrdersController.Manage`, `UpdateStatus`). |
| `REQ-F-09` | XML vámadatlap export | Az `Admin` bármely létező megrendeléshez letölthesse a jól formázott UTF-8 XML vámadatlapot (`vam_adatlap_{id}.xml`), amely tartalmazza a rendelés, az ügyfél, a jármű és a pénzügyi bontás adatait (`OrdersController.ExportXml`). |

### 2.2. Nem-funkcionális követelmények

| Azonosító | Kategória | Részletes elvárás |
|---|---|---|
| `REQ-NF-01` | Biztonság (RBAC & Fiókvédelem) | Szerepkör-alapú hozzáférés-vezérlés (`[Authorize]`, `[Authorize(Roles = "Admin")]`), min. 8 karakteres erős jelszókövetelmény, egyedi e-mail cím és 5 sikertelen kísérlet után 15 perces fiókzárolás (`Lockout`). |
| `REQ-NF-02` | Biztonság (CSRF & Open Redirect) | Globális `AutoValidateAntiforgeryTokenAttribute` minden HTTP POST végponton, valamint `Url.IsLocalUrl` és `LocalRedirect` használata a `returnUrl` átirányításoknál. |
| `REQ-NF-03` | Adatintegritás | Kliensoldali ármanipuláció kizárása szerveroldali költség-újraszámítással, valamint `DeleteBehavior.Restrict` idegenkulcs-védelem a `Cars` és `AspNetUsers` felé. |
| `REQ-NF-04` | Architektúra | Vékony kontrollerek (`Controllers/`), üzleti logika `Services/` és `Models/` osztályokban, SQLite adatbázis EF Core Code First migrációkkal. |
| `REQ-NF-05` | Tesztelhetőség | Determinisztikus xUnit egységtesztek a számítási logikára az opcionális `currentYear` paraméter támogatásával. |
| `REQ-NF-06` | Használhatóság és lokalizáció | Egységes magyar nyelvű felhasználói felület, Bootstrap 5 reszponzív megjelenítés és magyar nyelvű validációs hibaüzenetek. |

### 2.3. User Story-k

#### `US-01`: Veterán (OT) importköltség ellenőrzése érdeklődőként
- **Szerepkör:** Látogató / Ügyfél
- **Igény:** Szeretném látni a legalább 30 éves járművek tételes importkalkulációját, hogy össze tudjam hasonlítani a teljes bekerülési költséget a normál importtal.
- **Elfogadási kritériumok (Given / When / Then):**
  - **Given** létezik a katalógusban egy 1992-es, japán származású, elérhető jármű (`Nissan Skyline GT-R (R32)`),
  - **When** megnyitom az autókatalógust, majd a jármű részletező oldalát (`/Cars/Details/1`),
  - **Then** a rendszer megjeleníti a zöld *„Veterán (OT) vámkedvezmény”* jelvényt, 650 000 Ft szállítási díjat, 0 Ft vámot, 5%-os ÁFÁ-t, 250 000 Ft regisztrációs díjat és a pontos végösszeget.

#### `US-02`: Megrendelés leadása szerveroldali kalkulációval
- **Szerepkör:** Bejelentkezett ügyfél (`Customer`)
- **Igény:** Szeretnék a kiválasztott jármű adatlapjáról közvetlenül megrendelést indítani, és később nyomon követni annak állapotát.
- **Elfogadási kritériumok (Given / When / Then):**
  - **Given** bejelentkeztem egy `Customer` szerepkörű fiókkal, és megtekintek egy elérhető autót (`/Cars/Details/{id}`),
  - **When** rákattintok a *„Megrendelés indítása ezen a kalkulált áron”* gombra,
  - **Then** a szerver újraszámolja az importköltségeket, elmenti a megrendelést `Ajánlatkérés` státusszal az adatbázisba, és átirányít a `/Orders/MyOrders` oldalra egy sikeres visszaigazoló üzenettel.

#### `US-03`: Megrendelés állapotának léptetése és lezárt rendelés védelme
- **Szerepkör:** Adminisztrátor (`Admin`)
- **Igény:** Szeretném a megrendelések státuszát az aktuális fázisnak megfelelően frissíteni, miközben a rendszer megakadályozza a lezárt rendelések utólagos módosítását.
- **Elfogadási kritériumok (Given / When / Then):**
  - **Given** `Admin` jogosultsággal megnyitom a `/Orders/Manage` felületet, és létezik egy `Ajánlatkérés` státuszú rendelés,
  - **When** átállítom a státuszát `Beszerzés alatt`, majd később `Átadva` állapotra,
  - **Then** a rendszer menti a változásokat, az `Átadva` állapotú sorban a módosító űrlap helyett *„Lezárt rendelés (nem módosítható)”* jelzés jelenik meg, és egy direkt POST kérés is elutasításra kerül a szerveren.

#### `US-04`: XML vámadatlap exportálása és szerepkör-védelem
- **Szerepkör:** Adminisztrátor (`Admin`) / Jogosulatlan `Customer`
- **Igény:** Adminisztrátorként le szeretném tölteni a vámkezeléshez szükséges XML fájlt, miközben az ügyfelek nem férhetnek hozzá ehhez a művelethez.
- **Elfogadási kritériumok (Given / When / Then):**
  - **Given** létezik az #1-es számú megrendelés az adatbázisban,
  - **When** `Admin` felhasználóként meghívom a `/Orders/ExportXml/1` végpontot,
  - **Then** letöltődik a `vam_adatlap_1.xml` (`application/xml`) fájl a rendelés, ügyfél, jármű és pénzügyi bontás adataival;
  - **When** viszont `Customer` felhasználó próbálja megnyitni a `/Orders/ExportXml/1` vagy `/Orders/Manage` címet,
  - **Then** a rendszer megtagadja a hozzáférést és a `/Account/Denied` oldalra irányítja.

---

## 3. Üzleti folyamat és Állapotgép

### 3.1. A megrendelés életciklusa
1. **Ajánlatkérés (`Ajanlatkeres`):** Az ügyfél a jármű adatlapjáról elindítja a megrendelést. A rendszer rögzíti a pillanatnyi, szerveroldalon ellenőrzött költségeket.
2. **Beszerzés alatt (`BeszerzesAlatt`):** Az importőr ellenőrzi és lefoglalja/megvásárolja a járművet a célországban.
3. **Szállítás alatt (`SzallitasAlatt`):** A jármű tengeri/szárazföldi szállítása megkezdődik Magyarország felé.
4. **Vámkezelés (`Vamkezeles`):** A jármű megérkezik az EU-s/magyar vámhatárhoz; az Admin exportálja az XML vámadatlapot.
5. **Lezárás (`Atadva` vagy `Elutasitva`):** Sikeres vámkezelés és honosítás után a jármű átadásra kerül (`Atadva`), vagy bármely nyitott fázisból elutasítható a megrendelés (`Elutasitva`). Mindkét állapot végleges.

### 3.2. Állapotgép diagram

```mermaid
stateDiagram-v2
    [*] --> Ajanlatkeres: "Megrendeles leadasa"
    Ajanlatkeres --> BeszerzesAlatt: "Jovahagyas / beszerzes"
    Ajanlatkeres --> SzallitasAlatt: "Kozvetlen szallitas"
    Ajanlatkeres --> Vamkezeles: "Vamkezeles inditasa"
    Ajanlatkeres --> Atadva: "Lezaras atadassal"
    Ajanlatkeres --> Elutasitva: "Elutasitas"

    BeszerzesAlatt --> SzallitasAlatt: "Szallitas inditasa"
    BeszerzesAlatt --> Vamkezeles: "Vamkezeles inditasa"
    BeszerzesAlatt --> Atadva: "Lezaras atadassal"
    BeszerzesAlatt --> Elutasitva: "Elutasitas"

    SzallitasAlatt --> Vamkezeles: "Beerkezes vamudvarba"
    SzallitasAlatt --> Atadva: "Lezaras atadassal"
    SzallitasAlatt --> Elutasitva: "Elutasitas"

    Vamkezeles --> Atadva: "Sikeres vamolas es atadas"
    Vamkezeles --> Elutasitva: "Elutasitas"

    Atadva --> [*]
    Elutasitva --> [*]
```

### 3.3. Állapotátmeneti szabályok táblázata (`OrderStatusExtensions.CanTransitionTo`)

| Aktuális állapot (`OrderStatus`) | Megjelenített név | Engedélyezett célállapotok | Tiltott átmenetek és indoklás |
|---|---|---|---|
| `Ajanlatkeres` (0) | Ajánlatkérés | `BeszerzesAlatt`, `SzallitasAlatt`, `Vamkezeles`, `Atadva`, `Elutasitva` | `Ajanlatkeres` (önmagába nem léphet). |
| `BeszerzesAlatt` (1) | Beszerzés alatt | `SzallitasAlatt`, `Vamkezeles`, `Atadva`, `Elutasitva` | `Ajanlatkeres` (visszalépés tiltott), `BeszerzesAlatt`. |
| `SzallitasAlatt` (2) | Szállítás alatt | `Vamkezeles`, `Atadva`, `Elutasitva` | `Ajanlatkeres`, `BeszerzesAlatt` (visszalépés tiltott), `SzallitasAlatt`. |
| `Vamkezeles` (3) | Vámkezelés | `Atadva`, `Elutasitva` | `Ajanlatkeres`, `BeszerzesAlatt`, `SzallitasAlatt` (visszalépés tiltott), `Vamkezeles`. |
| `Atadva` (4) | Átadva | *Nincs (lezárt végállapot)* | Minden átmenet tiltott (`IsClosed() == true`). |
| `Elutasitva` (5) | Elutasítva | *Nincs (lezárt végállapot)* | Minden átmenet tiltott (`IsClosed() == true`). |

---

## 4. Rendszerarchitektúra és Adatmodell

### 4.1. C4 – 1. szint: System Context diagram

```mermaid
flowchart TB
    customer["Ügyfél / Érdeklődő (Customer)"]
    admin["Importőr / Rendszergazda (Admin)"]
    customs["Vámügyintéző (Külső fogyasztó)"]

    system["AutoImportManager (ASP.NET Core MVC Webalkalmazás)"]
    sqlite[("SQLite Adatbázis (autoimport.db)")]
    unsplash["Külső képtárhely (Unsplash CDN)"]

    customer -->|"Katalógus böngészése, kalkuláció, rendelés (HTTPS)"| system
    admin -->|"Flotta CRUD, státuszkezelés, XML export (HTTPS)"| system
    system -->|"Letölthető vámadatlap (XML)"| customs
    system -->|"Adatok olvasása és írása (EF Core)"| sqlite
    customer -.->|"Járműfotók betöltése (HTTPS)"| unsplash
    admin -.->|"Járműfotók betöltése (HTTPS)"| unsplash
```

### 4.2. C4 – 2. szint: Container diagram

```mermaid
flowchart TB
    browser["Felhasználói Böngésző (Razor HTML, Bootstrap 5, jQuery Validation)"]

    subgraph app["AutoImportManager Webalkalmazás (.NET 10 / ASP.NET Core MVC)"]
        controllers["MVC Kontrollerek (Home, Cars, Account, Orders)"]
        auth["ASP.NET Core Identity és Cookie Hitelesítés (RBAC, CSRF, Lockout)"]
        services["Üzleti Szolgáltatások (ImportCalculatorService, OrderService)"]
        ef["Adatelérési réteg (AppDbContext - EF Core 10)"]
    end

    db[("SQLite Adatbázis (autoimport.db)")]

    browser -->|"HTTP/HTTPS kérések és űrlap POST + CSRF token"| controllers
    controllers -->|"Hitelesítés és szerepkör ellenőrzés"| auth
    controllers -->|"Kalkuláció, rendelés-workflow, XML generálás"| services
    auth -->|"Felhasználók és szerepkörök kezelése"| ef
    services -->|"LINQ lekérdezések és mentés"| ef
    controllers -->|"Jármű katalógus és CRUD lekérdezések"| ef
    ef -->|"SQLite lekérdezések és tranzakciók"| db
```

### 4.3. Adatbázis ER-diagram

```mermaid
erDiagram
    Cars {
        int Id PK
        string Brand
        string Model
        int Year
        string OriginCountry
        decimal BasePriceHuf
        int EngineCc
        string ImageUrl
        bool IsAvailable
    }

    ImportOrders {
        int Id PK
        int CarId FK
        string UserId FK
        string CustomerName
        decimal ShippingCostHuf
        decimal CustomsDutyHuf
        decimal VatHuf
        decimal RegistrationFeeHuf
        decimal TotalEstimatedCostHuf
        bool IsVeteranImport
        int Status
        DateTime CreatedAt
    }

    AspNetUsers {
        string Id PK
        string FullName
        string UserName
        string Email
        string PasswordHash
        bool LockoutEnabled
        int AccessFailedCount
    }

    AspNetRoles {
        string Id PK
        string Name
        string NormalizedName
    }

    AspNetUserRoles {
        string UserId PK,FK
        string RoleId PK,FK
    }

    Cars ||--o{ ImportOrders : "CarId (Restrict)"
    AspNetUsers ||--o{ ImportOrders : "UserId (Restrict)"
    AspNetUsers ||--o{ AspNetUserRoles : "UserId (Cascade)"
    AspNetRoles ||--o{ AspNetUserRoles : "RoleId (Cascade)"
```

---

## 5. Architektúra Döntési Napló (ADR)

### ADR-0001: SQLite és Entity Framework Core Code First választása
- **Státusz:** Elfogadva
- **Kontextus:** Az egyetemi projektben olyan relációs adatbázisra és adatelérési technológiára volt szükség, amely minden fejlesztői gépen (külső adatbázis-szerver telepítése nélkül) azonnal futtatható, ugyanakkor támogatja a tiszta sémaverziózást és a LINQ-alapú lekérdezéseket.
- **Döntés:** A rendszer **SQLite** (`Data Source=autoimport.db`) adatbázist használ **Entity Framework Core 10 Code First** migrációkkal (`InitialCreate`, majd `AddIdentity` az Identity táblák és az `ImportOrders.UserId` kapcsolat bevezetéséhez).
- **Indoklás:**
  - Egyetlen hordozható adatbázisfájl (`autoimport.db`), nulla külső szerverkonfigurációs igény.
  - A kétlépcsős migráció pontosan követhetővé teszi a sémaváltozásokat az üzleti tábláktól az Identity integrációig.
  - Az EF Core absztrakciója miatt az adatbázis-motor később minimális módosítással cserélhető PostgreSQL-re vagy SQL Serverre.
- **Következmények / Kompromisszumok:** Nagy párhuzamos írásterhelésnél az SQLite fájlzárolása korlátot jelent (WAL móddal enyhítve), illetve a `decimal` típusok az SQLite-ban `TEXT` oszlopként tárolódnak (`HasPrecision(18, 2)` metaadattal), ami a `decimal`-alapú .NET kerekítési pontosságot megőrzi, de SQL oldali numerikus összehasonlításnál figyelembe veendő.

### ADR-0002: Üzleti logika kiszervezése Service rétegbe és XML export alkalmazása
- **Státusz:** Elfogadva
- **Kontextus:** Az importkalkuláció (származásfüggő díjak, 30 éves veterán határérték, kerekítési szabályok) és a rendelési állapotgép komplex üzleti logikát képvisel, amelynek könnyen tesztelhetőnek és manipulációval szemben védettnek kell lennie. Emellett a vámkezelési folyamat szabványos adatátadást igényel.
- **Döntés:** Az üzleti szabályokat külön interfésszel rendelkező Scoped szolgáltatásokba (`IImportCalculatorService` / `ImportCalculatorService` és `IOrderService` / `OrderService`) és a modell-bővítménybe (`OrderStatusExtensions`) szerveztük ki; a vámadatlapot külső függőség nélkül, a .NET beépített `System.Xml.Linq.XDocument` osztályával állítjuk elő.
- **Indoklás:**
  - A kontrollerek (`CarsController`, `OrdersController`) vékonyak maradnak, kizárólag a HTTP kérés/válasz és jogosultság kezelésére koncentrálnak.
  - A kalkulációs logika adatbázis és HTTP kontextus nélkül, determinisztikusan (`currentYear` paraméterrel) egységtesztelhető xUnit-tal.
  - Megrendeléskor (`OrderService.CreateOrderAsync`) a szerver mindig újraszámolja az összegeket, így a böngészőből küldött esetleges hamisított áradatok hatástalanok.
  - Az `XDocument` + UTF-8 `XmlWriter` (BOM nélkül) tiszta, validálható XML szerkezetet ad külső NuGet csomagok nélkül.
- **Következmények / Kompromisszumok:** Több osztály jön létre, mint egy „minden a kontrollerben” megoldásnál, viszont az üzleti logika újrafelhasználható, biztonságos és egyértelműen tesztelhető marad.

---

## 6. Tesztelési terv és Követési Mátrix (RTM)

### 6.1. Tesztelési stratégia
- **Egységtesztek (`AutoImportManager.Tests`):** xUnit `[Fact]` és `[Theory]` tesztek az `ImportCalculatorService` számítási szabályainak és a 29/30 éves határértéknek az ellenőrzésére (`dotnet test AutoImportManager.Tests`).
- **Integrációs / Végponttól-végpontig (E2E) ellenőrzés:** Izolált SQLite adatbázison végrehajtott HTTP munkamenet-tesztek, amelyek ellenőrzik a regisztrációt, bejelentkezést, CSRF védelmet, Open Redirect védelmet, jogosultsági tiltásokat (`403` / `/Account/Denied`), az állapotgép-lezárást, a jármű CRUD-ot és az XML exportot.

### 6.2. Konkrét tesztesetek

| Teszt ID | Megnevezés / Szcenárió | Bemenet / Előfeltétel | Elvárt eredmény | Típus |
|---|---|---|---|---|
| `TC-01` | 29 éves (normál) autó vám- és ÁFA-számítása | 1997-es japán autó, 10 000 000 Ft alapár, `currentYear = 2026` | `IsVeteranImport = false`, Szállítás: 650 000 Ft, Vám: 1 065 000 Ft (10%), ÁFA: 3 163 050 Ft (27%), Összesen: 15 128 050 Ft. | xUnit (`[Fact]`) |
| `TC-02` | 30 éves (határérték, veterán OT) autó számítása | 1996-os japán autó, 10 000 000 Ft alapár, `currentYear = 2026` | `IsVeteranImport = true`, Szállítás: 650 000 Ft, Vám: 0 Ft, ÁFA: 532 500 Ft (5%), Összesen: 11 432 500 Ft. | xUnit (`[Fact]`) |
| `TC-03` | Származási országonkénti szállítás és korhatár-variációk | Japán (650e), USA (550e), Egyéb (350e), 29 / 30 / 5 / 36 éves járművek | Mind a 4 `[InlineData]` soron pontos szállítási díj, vám, ÁFA, 250 000 Ft regisztráció és végösszeg. | xUnit (`[Theory]`) |
| `TC-04` | Jogosulatlan Admin hozzáférés és Open Redirect védelem | `Customer` munkamenet; valamint `Login?returnUrl=https://evil.com` | `/Orders/Manage` és `/Cars/Create` átirányít a `/Account/Denied` oldalra; külső `returnUrl` esetén `/` címre történik az átirányítás. | HTTP E2E |
| `TC-05` | Állapotgép léptetés és lezárt rendelés módosításának tiltása | Meglévő megrendelés: `Ajanlatkeres -> BeszerzesAlatt -> Atadva`, majd `Atadva -> Ajanlatkeres` POST | Az `Atadva` állapotig az átmenet sikeres, utána az `UpdateStatus` hibaüzenettel megtagadja a módosítást (`már lezárt`). | HTTP E2E |
| `TC-06` | Szerveroldali rendelésrögzítés és XML vámadatlap export | Bejelentkezett ügyfél rendel az 1-es autóra, Admin exportálja: `/Orders/ExportXml/1` | A rendelés 20 357 500 Ft-tal mentődik (`Ajánlatkérés`); az export `200 OK`, `application/xml`, `vam_adatlap_1.xml`, érvényes `<VamAdatlap>` XML-lel. | HTTP E2E |

### 6.3. Követelmény Követési Mátrix (RTM)

| Követelmény ID | Megvalósító komponens / osztály | Kapcsolódó teszteset(ek) | Állapot |
|---|---|---|---|
| `REQ-F-01` | `Controllers/CarsController.cs` (`Index`), `Views/Cars/Index.cshtml` | HTTP katalógus- és szűrésellenőrzés | Teljesítve |
| `REQ-F-02` | `Services/ImportCalculatorService.cs`, `Models/ViewModels/ImportCalculationViewModel.cs` | `TC-01`, `TC-02`, `TC-03` | Teljesítve |
| `REQ-F-03` | `Models/Car.cs` (`IsVeteran()`), `Services/ImportCalculatorService.cs` | `TC-01`, `TC-02`, `TC-03` | Teljesítve |
| `REQ-F-04` | `Models/AppUser.cs`, `Controllers/AccountController.cs`, `Program.cs` | `TC-04` | Teljesítve |
| `REQ-F-05` | `Controllers/OrdersController.cs` (`Create`), `Services/OrderService.cs` | `TC-06` | Teljesítve |
| `REQ-F-06` | `Controllers/OrdersController.cs` (`MyOrders`), `Views/Orders/MyOrders.cshtml` | `TC-06` | Teljesítve |
| `REQ-F-07` | `Controllers/CarsController.cs` (`Create/Edit/Delete`), `Views/Cars/*.cshtml` | `TC-04`, Admin CRUD E2E | Teljesítve |
| `REQ-F-08` | `Models/OrderStatus.cs`, `Services/OrderService.cs`, `Controllers/OrdersController.cs` | `TC-05` | Teljesítve |
| `REQ-F-09` | `Services/OrderService.cs` (`GenerateCustomsXmlAsync`), `OrdersController.ExportXml` | `TC-06` | Teljesítve |
| `REQ-NF-01` | `Program.cs` (`AddIdentity`, `Lockout`), `[Authorize(Roles = "Admin")]` | `TC-04` | Teljesítve |
| `REQ-NF-02` | `Program.cs` (`AutoValidateAntiforgeryTokenAttribute`), `AccountController` (`LocalRedirect`) | `TC-04`, CSRF POST próba | Teljesítve |
| `REQ-NF-03` | `OrderService.CreateOrderAsync`, `AppDbContext.cs` (`DeleteBehavior.Restrict`) | `TC-06` | Teljesítve |
| `REQ-NF-04` | `Services/`, `Models/`, `Data/AppDbContext.cs`, `Migrations/` | Összes fordítás és migráció | Teljesítve |
| `REQ-NF-05` | `AutoImportManager.Tests/ImportCalculatorTests.cs` | `TC-01`, `TC-02`, `TC-03` | Teljesítve |
| `REQ-NF-06` | `Views/**/*.cshtml`, `Views/Shared/_Layout.cshtml` | Minden nézet renderelési ellenőrzése | Teljesítve |
