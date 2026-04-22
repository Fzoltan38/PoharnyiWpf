# Pohárnyí – Felhasználói dokumentáció

---

## Tartalomjegyzék

1. [Az alkalmazás célja](#1-az-alkalmazás-célja)
2. [Rendszerkövetelmények és indítás](#2-rendszerkövetelmények-és-indítás)
3. [Bejelentkezés menete](#3-bejelentkezés-menete)
4. [Jogosultságok magyarázata](#4-jogosultságok-magyarázata)
5. [Az admin felület bemutatása](#5-az-admin-felület-bemutatása)
6. [CRUD műveletek használata](#6-crud-műveletek-használata)
7. [Hibaüzenetek jelentése](#7-hibaüzenetek-jelentése)
8. [Alapvető használati példák](#8-alapvető-használati-példák)

---

## 1. Az alkalmazás célja

A **Pohárnyí Admin** alkalmazás egy bárban vagy vendéglátóhelyen használható asztali szoftver,
amelynek célja az adatbázisban tárolt adatok egyszerű, átlátható kezelése.

Az alkalmazáson keresztül az arra jogosult felhasználó (adminisztrátor) képes:

- megtekinteni, hozzáadni, módosítani és törölni az **italokat** (italok listája, ár, leírás),
- kezelni az italokhoz kapcsolódó **értékeléseket** (csillagok, kommentek),
- nyomon követni és szerkeszteni a **rendeléseket** (időpont, tartalom, végösszeg),
- adminisztrálni a **felhasználói fiókokat** (név, e-mail, jelszó, szerepkör).

Az alkalmazás kizárólag adminisztrátori jogkörű felhasználók számára érhető el.

---

## 2. Rendszerkövetelmények és indítás

### Szükséges szoftverek

| Szoftver | Verzió |
|---|---|
| .NET Runtime | 8.0 vagy újabb |
| MySQL szerver | 5.7 / 10.4 (MariaDB) vagy újabb |
| Operációs rendszer | Windows 10 / 11 |

### Adatbázis előkészítése

Mielőtt az alkalmazást először elindítod, futtasd le a mellékelt `poharnyi_update.sql`
fájlt a MySQL-ben (pl. phpMyAdmin-ban):

```sql
USE `poharnyi`;
ALTER TABLE `userdata`
  ADD COLUMN `szerepkor` VARCHAR(10) NOT NULL DEFAULT 'USER' AFTER `password`;
```
Alapértelmezett admin fiók létrehozása (ha még nem létezik) törénik meg, admin felhsználónévvel 
és admin jelszóval.


### Kapcsolati beállítások

Ha a MySQL szerver nem az alapértelmezett beállításokkal fut (pl. más jelszó vagy port),
nyisd meg a `Config.cs` fájlt, és módosítsd a kapcsolati sztringet:

```csharp
// Config.cs
public static string ConnectionString =>
    "server=localhost;port=3306;database=poharnyi;user=root;password=;...";
```

### Az alkalmazás elindítása

Kattints duplán a lefordított `.exe` fájlra, vagy Visual Studio-ból indítsd el a projektet
(**F5** vagy **Ctrl+F5**). Megjelenik a bejelentkezési ablak.

---

## 3. Bejelentkezés menete

Az alkalmazás indításakor automatikusan a **Bejelentkezési ablak** nyílik meg.

```
┌──────────────────────────────────┐
│          Pohárnyí                │
│         Admin belépés            │
│                                  │
│  Felhasználónév                  │
│  ┌────────────────────────────┐  │
│  │ asd                        │  │
│  └────────────────────────────┘  │
│                                  │
│  Jelszó                          │
│  ┌────────────────────────────┐  │
│  │ ••••••••                   │  │
│  └────────────────────────────┘  │
│                                  │
│  ┌────────────────────────────┐  │
│  │      Bejelentkezés         │  │
│  └────────────────────────────┘  │
└──────────────────────────────────┘
```

### Lépések

1. Írd be a **felhasználónevedet** a felső mezőbe.
2. Írd be a **jelszavadat** az alsó mezőbe (a karakterek csillaggal rejtve jelennek meg).
3. Kattints a **Bejelentkezés** gombra, vagy nyomj **Enter**-t.
4. Ha az adatok helyesek és a fiókod ADMIN jogkörű, az admin felület nyílik meg.

### Mi történik bejelentkezéskor?

Az alkalmazás az adatbázisban ellenőrzi a megadott felhasználónevet, majd az ahhoz
tárolt jelszókivonattal összeveti a beírt jelszót. Ha minden helyes, megvizsgálja
a felhasználó szerepkörét.

> **Tipp:** A bejelentkezés gomb az Enter billentyűvel is aktiválható.

---

## 4. Jogosultságok magyarázata

Az alkalmazás kétféle szerepkört ismer:

### ADMIN

- Teljes hozzáférés az admin felülethez.
- Minden adatot megtekinthet, létrehozhat, szerkeszthet és törölhet.
- Más felhasználók szerepkörét is megváltoztathatja.

### USER

- **Nem** léphet be az admin alkalmazásba.
- Bejelentkezési kísérletkor a következő üzenet jelenik meg:

  > *„Nincs jogosultságod a belépéshez."*

- A USER szerepkörű fiókok jellemzően a webáruházon vagy más felületen keresztül
  aktívak, de az admin alkalmazáshoz nincs hozzáférésük.

### Szerepkör beállítása

A szerepkört az admin felület **Felhasználók** fülén lehet módosítani
(részletek a 6. fejezetben). Mindig legyen legalább egy ADMIN fiók az
adatbázisban, különben senki sem tud belépni.

---

## 5. Az admin felület bemutatása

Sikeres bejelentkezés után az **Admin felület** ablak nyílik meg.

```
┌─────────────────────────────────────────────────────────────┐
│  Pohárnyí Admin                          [Kijelentkezés]    │
├─────────────────────────────────────────────────────────────┤
│  Italok │ Értékelések │ Rendelések │ Felhasználók           │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│  [+ Hozzáadás] [Szerkesztés] [Törlés] [Frissítés]          │
│                                                             │
│  ┌─────┬──────────────┬──────────┬─────────────┐           │
│  │ ID  │ Név          │ Ár (Ft)  │ Leírás      │           │
│  ├─────┼──────────────┼──────────┼─────────────┤           │
│  │ 1   │ Mojito       │ 1850     │ Friss...    │           │
│  │ 2   │ Pina Colada  │ 2100     │ Ananász...  │           │
│  └─────┴──────────────┴──────────┴─────────────┘           │
│                                                             │
└─────────────────────────────────────────────────────────────┘
```

### Fő elemek

| Elem | Leírás |
|---|---|
| **Fejléc sáv** | Az alkalmazás neve és a Kijelentkezés gomb |
| **Fülsor** | Váltás az adatbázis táblái között |
| **Eszköztár** | Hozzáadás, Szerkesztés, Törlés, Frissítés gombok |
| **Adattábla** | Az aktuális tábla összes adata sorokban |
| **Állapotsor** | Műveletek visszajelzése (pl. „Ital sikeresen hozzáadva.") |

### A négy fül

#### Italok
Az étlapon szereplő italok adatai: azonosító, megnevezés, ár (forintban),
leírás és a képhez tartozó fájlnév.

#### Értékelések
Az italokhoz beérkezett vásárlói vélemények: melyik italról szól (Ital ID),
hány csillagot kapott (1–5), a szöveges komment és a beküldés dátuma.

#### Rendelések
A leadott rendelések listája: sorszám, az időpont, a végösszeg és a rendelt
tételek JSON-formátumú részletezése.

#### Felhasználók
A regisztrált fiókokat listázza: azonosító, felhasználónév, e-mail cím és
szerepkör. A jelszókivonatok biztonsági okokból nem láthatók a táblában.

### Kijelentkezés

A jobb felső sarokban lévő **Kijelentkezés** gombra kattintva az alkalmazás
visszatér a bejelentkezési ablakhoz.

---

## 6. CRUD műveletek használata

Minden táblán ugyanaz a négy gomb jelenik meg az eszköztárban:

| Gomb | Betűszó | Funkció |
|---|---|---|
| **+ Hozzáadás** | Create | Új rekord létrehozása |
| **Szerkesztés** | Update | Kijelölt rekord módosítása |
| **Törlés** | Delete | Kijelölt rekord végleges törlése |
| **Frissítés** | Read | Adatok újratöltése az adatbázisból |

> **Fontos:** A Szerkesztés és Törlés gombok csak akkor aktívak,
> ha előbb kijelöltél egy sort a táblázatban.

---

### 6.1 Hozzáadás (új rekord létrehozása)

1. Kattints a **+ Hozzáadás** gombra.
2. Megnyílik egy párbeszédablak az üres mezőkkel.
3. Töltsd ki a kötelező mezőket (a csillaggal jelöltek `*` kötelezőek).
4. Kattints a **Mentés** gombra.
5. A sikeres mentés után az új sor megjelenik a táblázatban.

Ha egy mezőt üresen hagysz vagy hibás értéket írsz be, az alkalmazás
figyelmeztető üzenetet jelenít meg és nem engedi a mentést.

---

### 6.2 Szerkesztés (meglévő rekord módosítása)

1. Kattints a módosítani kívánt **sorra** a táblázatban (a sor kék hátteret kap).
2. Kattints a **Szerkesztés** gombra.
3. A megnyíló ablakban az aktuális adatok már ki vannak töltve.
4. Módosítsd a kívánt mezőket.
5. Kattints a **Mentés** gombra.

> **Megjegyzés a jelszóhoz:** A Felhasználók fülön a szerkesztési ablakban
> megjelenik egy **„Új jelszó"** nevű mező. Ha ezt üresen hagyod, a jelszó
> változatlan marad. Ha kitöltöd, az alkalmazás az új jelszót titkosítva menti az
> adatbázisba.

---

### 6.3 Törlés (rekord végleges eltávolítása)

1. Jelöld ki a törölni kívánt sort.
2. Kattints a **Törlés** gombra.
3. Egy megerősítő párbeszédablak jelenik meg:

   > *„Biztosan törli: [rekord neve]?"*

4. Kattints az **Igen** gombra a végleges törléshez, vagy a **Nem** gombra a visszavonáshoz.

> ⚠️ **Figyelem:** A törlés visszavonhatatlan. Az eltávolított adatok
> nem állíthatók vissza az alkalmazáson belül.

---

### 6.4 Frissítés (adatok újratöltése)

Kattints a **Frissítés** gombra, ha az adatokat újra be szeretnéd tölteni az
adatbázisból. Ez akkor hasznos, ha más felhasználó vagy rendszer módosított
az adatokon azóta, hogy megnyitottad a fület.

---

### 6.5 Táblánkénti különleges mezők

#### Italok – mezők

| Mező | Kötelező | Leírás |
|---|---|---|
| Megnevezés | ✅ | Az ital neve (pl. „Mojito") |
| Ár (Ft) | ✅ | Egész szám, nem lehet negatív |
| Leírás | ❌ | Szabad szöveges leírás |
| Kép fájlnév | ❌ | A képfájl neve (pl. „mojito.jpg") |

#### Értékelések – mezők

| Mező | Kötelező | Leírás |
|---|---|---|
| Ital ID | ✅ | Annak az italnak az azonosítója, amelyre az értékelés vonatkozik |
| Csillag | ✅ | 1-től 5-ig terjedő egész szám |
| Komment | ✅ | A vásárló szöveges véleménye |

> A dátum a mentés pillanatában automatikusan kerül rögzítésre.

#### Rendelések – mezők

| Mező | Kötelező | Leírás |
|---|---|---|
| Végösszeg (Ft) | ✅ | A rendelés teljes összege forintban |
| Tartalom | ✅ | A rendelt tételek JSON-formátumban |

> Az időpont mentéskor automatikusan kerül rögzítésre.

#### Felhasználók – mezők

| Mező | Kötelező | Leírás |
|---|---|---|
| Felhasználónév | ✅ | Egyedi bejelentkezési név |
| Email | ✅ | Az e-mail cím |
| Szerepkör | ✅ | `ADMIN` vagy `USER` (legördülőből választható) |
| Új jelszó | Csak új fióknál | Üresen hagyva a jelszó nem változik |

---

## 7. Hibaüzenetek jelentése

Az alkalmazás számos ellenőrzést végez, és egyértelmű üzenetekkel tájékoztat a
hibákról. Az alábbiakban a leggyakoribb üzenetek magyarázata található:

### Bejelentkezési üzenetek

| Üzenet | Ok | Teendő |
|---|---|---|
| *„Kérjük töltse ki az összes mezőt."* | Üres felhasználónév vagy jelszó mező | Töltsd ki mindkét mezőt |
| *„Hibás felhasználónév vagy jelszó."* | Nem létező felhasználó, vagy rossz jelszó | Ellenőrizd a beírt adatokat |
| *„Nincs jogosultságod a belépéshez."* | A fiók USER szerepkörű | ADMIN jogkörű fiókkal próbálj belépni |
| *„Adatbázis hiba: …"* | A MySQL szerver nem elérhető | Ellenőrizd, hogy a MySQL fut-e, és a `Config.cs` kapcsolati beállítás helyes-e |

### Szerkesztési / mentési üzenetek

| Üzenet | Ok | Teendő |
|---|---|---|
| *„A megnevezés kitöltése kötelező."* | Az Ital neve üres | Írd be az ital nevét |
| *„Az ár érvényes, nemnegatív egész szám legyen."* | Szöveget vagy negatív számot írtál be | Írj be egy egész számot (pl. 1850) |
| *„A csillag értéke 1 és 5 között kell legyen."* | Érvénytelen értékelés | Írj be 1–5 közötti számot |
| *„Az Ital ID érvényes pozitív szám legyen."* | Érvénytelen Ital ID | Ellenőrizd, hogy a hivatkozott ital létezik-e |
| *„Új felhasználónál a jelszó megadása kötelező."* | Új fiók jelszó nélkül | Adj meg jelszót az Új jelszó mezőben |
| *„Mentési hiba: …"* | Adatbázis-hiba mentés közben | Ellenőrizd a kapcsolatot, vagy az adatok egyediségét |
| *„Törlési hiba: …"* | Adatbázis-hiba törlés közben | Lehetséges, hogy másik tábla hivatkozik erre a rekordra |

### Törlési megerősítés

Törlés előtt mindig megjelenik egy megerősítő ablak. Ha véletlenül kattintottál
a Törlés gombra, válaszd a **Nem** lehetőséget — az adat nem törlődik.

---

## 8. Alapvető használati példák

### Példa 1 – Új ital felvitele

> *Helyzet: Megérkezett az új koktél, a „Tropical Sunset", amelyet 2 450 Ft-ért
> szeretnétek felvenni az étlapra.*

1. Kattints az **Italok** fülre.
2. Kattints a **+ Hozzáadás** gombra.
3. Töltsd ki a mezőket:
   - **Megnevezés:** `Tropical Sunset`
   - **Ár (Ft):** `2450`
   - **Leírás:** `Mangólé, ananász, fehér rum, grenadine.`
   - **Kép fájlnév:** `tropical_sunset.jpg` *(opcionális)*
4. Kattints a **Mentés** gombra.
5. Az ital megjelenik a listában.

---

### Példa 2 – Ital árának módosítása

> *Helyzet: A Mojito ára 1 850 Ft-ról 1 990 Ft-ra változik.*

1. Kattints az **Italok** fülre.
2. Kattints a **Mojito** sorra — a sor kék háttérrel kijelölődik.
3. Kattints a **Szerkesztés** gombra.
4. Módosítsd az **Ár** mezőt: `1990`
5. Kattints a **Mentés** gombra.

---

### Példa 3 – Értékelés törlése

> *Helyzet: Egy sértő vagy spam komment érkezett, amelyet törölni kell.*

1. Kattints az **Értékelések** fülre.
2. Keresd meg a törölni kívánt sort.
3. Kattints rá a kijelöléshez.
4. Kattints a **Törlés** gombra.
5. A megerősítő ablakban válaszd az **Igen** lehetőséget.

---

### Példa 4 – Új adminisztrátor létrehozása

> *Helyzet: Egy új kollégának adminisztrátori hozzáférést kell adni.*

1. Kattints a **Felhasználók** fülre.
2. Kattints a **+ Hozzáadás** gombra.
3. Töltsd ki a mezőket:
   - **Felhasználónév:** `ujadmin`
   - **Email:** `ujadmin@poharnyi.hu`
   - **Szerepkör:** `ADMIN` *(a legördülőből)*
   - **Új jelszó:** *(add meg a kívánt jelszót)*
4. Kattints a **Mentés** gombra.
5. Az új kolléga az `ujadmin` felhasználónévvel és a megadott jelszóval tud belépni.

---

### Példa 5 – Meglévő felhasználó szerepkörének módosítása

> *Helyzet: Egy USER fiókból ADMIN fiókot kell csinálni, vagy fordítva.*

1. Kattints a **Felhasználók** fülre.
2. Jelöld ki a felhasználó sorát.
3. Kattints a **Szerkesztés** gombra.
4. A **Szerepkör** legördülőből válaszd ki az `ADMIN` vagy `USER` értéket.
5. Az **Új jelszó** mezőt hagyd üresen (a jelszó nem változik).
6. Kattints a **Mentés** gombra.

---

### Példa 6 – Bejelentkezési hiba elhárítása

> *Helyzet: Az alkalmazás „Adatbázis hiba" üzenetet jelenít meg.*

1. Ellenőrizd, hogy a **MySQL szerver fut-e**:
   - Windows-on nyisd meg a Feladatkezelőt (Ctrl+Shift+Esc),
   - a Szolgáltatások fülön keress `mysql` vagy `mariadb` nevű eleget,
   - ha leállított állapotban van, indítsd el.
2. Ellenőrizd a `Config.cs` fájl kapcsolati beállítását:
   - Helyes-e a szerver neve (`server=localhost`)?
   - Helyes-e a port (`port=3306`)?
   - Helyes-e a felhasználónév és jelszó (`user=root;password=...`)?
3. Ha minden helyes, indítsd újra az alkalmazást.

---

*Pohárnyí Admin – belső dokumentáció*
