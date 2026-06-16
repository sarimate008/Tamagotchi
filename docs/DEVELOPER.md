# Borsodi Bakuganok – Fejlesztői dokumentáció

## 1. Projekt áttekintés
- **Technológiák:** WPF (.NET 8.0), C#
- **Projekt célja:** Virtuális kisállat szimulációja, amelynek állapotát a felhasználó kezeli. A kisállat különböző életkorban más-más tevékenységeket végez.  
- **Fő funkciók:**
  - Állapotok kezelése: éhség, szomjúság, boldogság, fáradtság
  - Véletlenszerű események: ételmérgezés, teleevés
  - Mini-játékok korfüggően
  - Mentés és betöltés
  - GUI (WPF) interakció

## 2. Pet és BaseModel architektúra

- **BaseModel**  
  - Ez minden kisállat ősosztálya.  
  - Legfőbb feladata, hogy **tárolja az állapotokat (`Need`)** és segítse a működést különböző segédfüggvényekkel.  
  - Fő funkciói:
    - `LastUpdated` – tárolja, mikor történt utoljára frissítés
    - `Refresh()` – frissíti az értéket az eltelt idő alapján
    - `GetValue()` – visszaadja az aktuális értéket, frissítve a Need-et

- **Need**  
  - Ez minden kisállat statisztikájának adattípusa (pl. Éhség, Szomjúság, Boldogság, Fáradtság).  
  - **Tulajdonságai:**
    - `DateTime LastUpdated` – az utolsó frissítés ideje  
    - `int Value` – a statisztika aktuális értéke  
  - **Fő funkciók:**
    - `Refresh()` – frissíti az értéket az eltelt idő alapján  
    - `GetValue()` – számolja és visszaadja az aktuális értéket (`int`) az eltelt idő figyelembevételével  

- **Pet**  
  - Minden kisállat objektum tartalmazza a `Need`-eket:  
    - `Hunger` (Éhség)  
    - `Thirst` (Szomjúság)  
    - `Happiness` (Boldogság)  
    - `Sleepness` (Fáradtság)  
  - Az akciók (`Eat()`, `Drink()`, `Play()`, `Sleep()`) a megfelelő `Need`-et frissítik a `Refresh()` metódus segítségével.  
  - Így a kisállat állapota **időalapú**, és a játék hosszabb szünet után is követi az állapotváltozásokat.  

## 3. SaveManager – Mentés és karakterkezelés

A `SaveManager` osztály felelős a kisállatok (`BaseModel`) **mentéséért, betöltéséért, frissítéséért és törléséért** a `characters.json` fájlban.

- **Save(BaseModel character)** – Ment egy karaktert; frissíti a `LastPlayed` időpontot, lecseréli a meglévőt, ha már létezik.
- **GetCharacters()** – Visszaadja az összes élő karakter listáját; törli a meghalt karaktereket.
- **GetById(Guid id)** – Lekér egy karaktert az azonosítója alapján.
- **Update(BaseModel updatedCharacter)** – Frissít egy karaktert a listában.
- **Delete(Guid id)** – Töröl egy karaktert az azonosítója alapján.
- **SaveAll(List<BaseModel> characters)** – Segédfüggvény, ami JSON formátumban menti az összes karaktert.

**Megjegyzés:**  
A SaveManager automatikusan kezeli az élő/meghalt karaktereket és a mentés idejét (`LastPlayed`), így a játék mindig naprakész állapotot kap.

## 4. Felhasználói felület (UI)

- A fő ablak a **Game.xaml**, ez a játék központi felülete.
- A fő ablak tartalmaz egy **ContentControl** mezőt, amiben a különböző **szobák** jelennek meg.
- Minden szoba **UserControl** formátumban készült, így könnyen cserélhető és bővíthető.
- A felhasználói interakciók (gombok, státuszok, mini-játékok) ezekben a UserControl-okban történnek.

## 5. Kisállat típusok

- A játékban három különböző **macska** közül lehet választani az új játék indításakor.  
- Mindhárom típus a **BaseModel**-ből öröklődik, így ugyanazokkal az alapfunkciókkal rendelkeznek.  
- A fő különbség a **színük**, ami vizuálisan segít a felhasználónak megkülönböztetni a kisállatokat.  
- Emellett a különböző színekhez **apró egyedi jellemzők** tartoznak:
  - Fehér macska – az alvás statisztika csökkenése kissé gyorsabb.  
  - Szürke macska – a szomjúság csökkenése kissé gyorsabb.  
  - Vörös macska – a boldogság csökkenése kissé gyorsabb.  
- A karakter létrehozásakor a felhasználó **nevet és színt** ad a kisállatnak, és ez határozza meg a megjelenését és a jellemzőit a játékban.
