# Testowanie Gier Komputerowych

Projekt Unity

## Struktura Folderów

Struktura folderów projektu jest zorganizowana w oparciu o oficjalne zalecenia dokumentacji Unity, aby zapewnić czyste, skalowalne i przyjazne dla współpracy środowisko.

- **`/docs`**: Zawiera dokumentację związaną z projektem.
- **`/testowanie-gier-komputerowych`**: Główny folder projektu Unity.
    - **`Assets/`**: Tutaj przechowywane są wszystkie zasoby gry. Struktura podkatalogów jest zorganizowana według typu zasobów dla przejrzystości i łatwości dostępu. Taki podział pomaga w efektywnym zarządzaniu różnymi aspektami zawartości gry.
        - **`Animations/`**: Przechowuje pliki animacji, w tym `Animation Clips` i `Animators`.
        - **`Audio/`**: Zawiera wszystkie zasoby związane z dźwiękiem, podzielone na:
            - **`Music/`**: Ścieżki muzyczne w tle.
            - **`SFX/`**: Efekty dźwiękowe dla akcji, interakcji z interfejsem użytkownika itp.
        - **`Materials/`**: Przechowuje wszystkie zasoby `Material` używane do renderowania modeli.
        - **`Models/`**: Zawiera modele 3D, skategoryzowane na:
            - **`Characters/`**: Modele postaci gracza i postaci niezależnych.
            - **`Environment/`**: Zasoby środowiskowe, takie jak budynki, teren i roślinność.
            - **`Props/`**: Różne rekwizyty, które wypełniają świat gry.
        - **`Prefabs/`**: Przechowuje `Prefaby`, czyli wstępnie skonfigurowane `GameObjects` wielokrotnego użytku.
        - **`Scenes/`**: Zawiera wszystkie pliki `Scene` dla gry, w tym:
            - **`Testing/`**: Sceny stworzone specjalnie do testowania mechanik i funkcji.
        - **`Scripts/`**: Mieści wszystkie skrypty C#, zorganizowane według funkcjonalności:
            - **`Player/`**: Skrypty związane z zachowaniem i sterowaniem gracza.
            - **`Enemy/`**: Skrypty dla sztucznej inteligencji i akcji przeciwników.
            - **`UI/`**: Skrypty do zarządzania elementami interfejsu użytkownika i interakcjami.
            - **`Utilities/`**: Skrypty pomocnicze, klasy statyczne i inne funkcje użytkowe.
        - **`Textures/`**: Zawiera wszystkie pliki tekstur używane dla `Materials`, `Models` i `UI`.
            - **`Characters/`**: Tekstury dla modeli postaci.
            - **`Environment/`**: Tekstury dla zasobów środowiskowych.
            - **`UI/`**: Tekstury i sprite'y dla elementów interfejsu użytkownika.
        - **`ThirdParty/`**: Dla zasobów zaimportowanych z Unity Asset Store lub innych źródeł zewnętrznych. Pomaga to oddzielić zasoby zewnętrzne od tych specyficznych dla projektu.
        - **`UI/`**: Zawiera zasoby specyficzne dla interfejsu użytkownika, takie jak niestandardowe czcionki lub inne zasoby UI niebędące teksturami.
    - **`ProjectSettings/`**: Zawiera wszystkie ustawienia dla całego projektu dotyczące fizyki, grafiki, jakości i innych. Są one kontrolowane wersją, aby zapewnić spójność na różnych maszynach i między współpracownikami.
    - **`Packages/`**: Ten folder zawiera plik `manifest.json`, który śledzi pakiety Unity używane w projekcie.

## Wersja

Do stworzenia projektu zostało wykorzystane Unity w wersji 6000.1.5f1.
