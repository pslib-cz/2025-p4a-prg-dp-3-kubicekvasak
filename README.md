## Factory Method

Řešení zadání: Nekonečný průchod hrou

    Identifikace návrhového vzoru Pro řešení tohoto problému jsme identifikovali a použili návrhový vzor Factory Method (Tovární metoda).

    Důvod zvoleného přístupu Zadání vyžadovalo, aby bylo možné přidávat nové lokace a k nim příslušná monstra bez úpravy hlavní herní smyčky.

    Proč Factory Method: Tento vzor nám umožňuje definovat rozhraní pro vytvoření objektu (monstra), ale samotné rozhodnutí, jaká třída se instanciuje, necháváme na potomcích (konkrétních lokacích).

    Každá lokace (např. Forest) funguje jako Creator, který "ví", jaký produkt (např. Bear) do něj patří.

    Popis implementace

    Abstrakce: Vytvořili jsme abstraktní třídu Location s metodou Enter() a abstraktní tovární metodou CreateMonster().

    Konkrétní třídy: Třídy jako Forest nebo LavaCave dědí z Location a implementují CreateMonster() tak, že vrací instanci konkrétního nepřítele (Bear, Demon).

    Rozšiřitelnost: Pro přidání nového obsahu stačí vytvořit novou třídu lokace (dědící z Location) a novou třídu monstra. Hlavní smyčka programu zůstává nedotčena a pracuje pouze s obecnými předky.