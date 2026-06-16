# Borsodi Bakuganok - Tamagotchi

## Rövid bemutató
Ez a program egy interaktív virtuális kisállatot szimulál. A felhasználó feladata gondoskodni róla, figyelni az állapotát, etetni, itatni és játszani vele. A kisállat korától és állapotától függően különböző tevékenységeket végez.

## Program indítása
- A program WPF-ben készült és **.NET 8.0** futtatókörnyezetet igényel.
- A program futtatható Visual Studio-ból (megnyitva a `.sln` fájlt és a projekt buildelésével), vagy a buildelt `.exe` fájl közvetlen megnyitásával (`bin\Debug\net8.0-windows\Tamagochi.exe`).
- A futtatáshoz **Windows operációs rendszer** szükséges.

## Új játék indítása
- A program indítása után két opció közül választhatunk: **új játék** és **játék betöltése**. Első indításkor még nem lesz betölthető állat.
- Az **új játék** gombra kattintva a karakter létrehozó oldalra kerülünk, ahol három színű macska közül kell választanunk, és meg kell adnunk a nevét.
- A **Tovább** gombra kattintva átkerülünk a rendes játék felületre.

## Játék betöltése
- A **játék betöltése** opció kiválasztása után ki lehet választani a még életben lévő állatok közül azt, amellyel játszani szeretnénk.
- Minden állatnál fel van tüntetve a pillanatnyi állapota és életkora.
- A **Delete** gombbal ki lehet törölni az állatot.

## Mentés
- A játék minden változásnál és kilépésnél is ment, így nem szükséges manuálisan menteni.

## Kisállat típusok
A játékban három különböző macska közül választhatsz:
- Fehér macska
  - Az alvás (fáradtság) gyorsabban csökken (2x sebességgel)
- Szürke macska
  - A szomjúság gyorsabban csökken (2x sebességgel)
- Vörös macska
  - A boldogság gyorsabban csökken (2x sebességgel)

A választott macska színe befolyásolja, hogy melyik statisztikára kell jobban figyelned a játék során.

## Állapotok
A kisállatnak 4 állapota van:
- Éhség
- Szomjúság
- Fáradtság
- Boldogság

## Játék folyamata
- A játékban három szoba található; minden szobában más-más értékeket lehet újratölteni.
- Minden érték 10 maximális pontról indul, és egyesével csökken percenként.
- Minden értéket csak akkor lehet újratölteni, ha az adott érték **8 pont vagy alatti**.
- Minden evésnél van **1/10-es esély**, hogy ételmérgezést kap, amitől dupla olyan gyorsan csökken az éhsége.
- Minden evésnél van **1/5-ös esély**, hogy teleeszi magát, amitől fele olyan gyorsan csökken az éhsége.
- A kert szobában háromféle minijáték található, amelyeket a kisállat kora alapján lehet játszani:
    - **5 év alatt**: Kattintós játék – 50x kell kattintani 10 másodperc alatt
    - **5–10 év között**: Kitalálós játék – ki kell találni a számot 1 és 100 között
    - **10 év felett**: Elkapós játék – a képernyőn véletlenszerű helyen megjelenő ételeket el kell kapni

## Játék vége
- A játékot akkor "nyeri" meg a felhasználó, ha a kisállat eléri a **15. életkort**.
- A játékot akkor "veszíti" el, ha a kisállat valamelyik statisztikája eléri a **0-t**.