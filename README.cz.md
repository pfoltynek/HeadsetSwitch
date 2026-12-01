# HeadsetSwitch

[English](README.md) | **Čeština**

Malá aplikace v oznamovací oblasti Windows (u hodin), která jedním klikem připojí nebo odpojí spárovaná Bluetooth sluchátka (AirPods, Logitech, Sony, Jabra, Bose…) a ikonou ukazuje jejich stav.

| Ikona | Stav |
|---|---|
| sluchátka + zelená tečka | připojeno |
| šedá sluchátka | odpojeno |
| žlutá tečka (vpravo dole) | připojuji / odpojuji |
| červená tečka | žádná spárovaná Bluetooth sluchátka |
| oranžová tečka vpravo nahoře | aktualizace stažena a připravena |

## Ovládání

- **Levý klik**: připojit / odpojit
- **Pravý klik**: menu se stavem, baterií, *Zařízení* (výběr sluchátek), *Nastavení Bluetooth…*, *Jazyk*, *Spustit při přihlášení*, *Zkontrolovat aktualizace* a *Konec*; je-li aktualizace připravena, je první položkou *Aktualizovat na verzi X a restartovat*

Když je spárovaných sluchátek víc, vyberou se naposledy zvolená, jinak právě připojená, jinak první v seznamu.

Menu i ikona sledují světlý / tmavý motiv Windows a přepnou se při jeho změně. Systémová okna se zprávami (např. chyby aktualizace) zůstávají ve stylu systému.

V podmenu *Jazyk* je *Automaticky* (jazyk Windows, pokud ho aplikace podporuje, jinak angličtina), English, Čeština, Slovenčina, Deutsch, Polski, Français, Español a Italiano.

## Jak to funguje

- Připojení používá stejný mechanismus jako tlačítko *Připojit* v Nastavení Windows: KS vlastnost `KSPROPERTY_ONESHOT_RECONNECT` / `DISCONNECT` na Bluetooth audio filtru (přes Core Audio `IDeviceTopology` → `IKsControl`). **Nevyžaduje admin práva.**
- V seznamu jsou jen sluchátka a headsety (podle typu audio výstupu, který Windows hlásí jako *Headphones* / *Headset*). Bluetooth reproduktory se nezobrazují. Profily jednoho zařízení (stereo A2DP a Hands-Free) se spojí podle Bluetooth adresy.
- Stav se sleduje přes `IMMNotificationClient` (okamžitě) a každých 30 s pro jistotu.
- Baterie:
  - u všech sluchátek, která ji hlásí Windows (přes Hands-Free profil, stejný údaj jako v Nastavení), se zobrazí jedno procento,
  - u Apple sluchátek (AirPods, Beats) navíc L / P / pouzdro z BLE advertisementů (Apple proximity pairing, krok 10 %). Je to orientační údaj, zobrazí se jen u připojených sluchátek vyndaných z pouzdra.
- Nastavení je v `HKCU\Software\HeadsetSwitch`, autostart v `HKCU\...\CurrentVersion\Run`. Log je v `%LOCALAPPDATA%\HeadsetSwitch\log.txt`.

Sluchátka musí být s počítačem **jednou spárovaná** v Nastavení → Bluetooth a zařízení. Aplikace je jen připojuje, nepáruje.

Omezení: sluchátka připojená jen přes Bluetooth LE Audio (bez klasického A2DP/Hands-Free) zatím podporovaná nejsou.

## Instalace

Podporováno: Windows 10/11 na x64 i ARM64 (nativní sestavení, bez emulace). Instalátor pro svůj systém stáhněte ze stránky [Releases](https://github.com/pfoltynek/HeadsetSwitch/releases) a spusťte ho: `HeadsetSwitch-win-x64-Setup.exe` (x64) nebo `HeadsetSwitch-win-arm64-Setup.exe` (ARM64). Architekturu zjistíte v Nastavení → Systém → Informace → Typ systému. Každá architektura se aktualizuje jen z vlastních souborů vydání. Instaluje se jen pro aktuálního uživatele do `%LOCALAPPDATA%\HeadsetSwitch`, nepotřebuje admin práva ani nainstalované .NET. Přidá zástupce do nabídky Start a zapne spouštění po přihlášení. `Setup.exe` zatím není podepsaný, takže může zobrazit varování SmartScreen: klikněte na *Další informace* → *Přesto spustit*.

- **První spuštění**: oznámení vás vyzve, ať sluchátka vyberete v menu v oznamovací oblasti v položce *Zařízení*. Když žádná nejsou spárovaná, kliknutím na oznámení otevřete nastavení Bluetooth ve Windows.
- **Aktualizace**: aplikace hledá novou verzi krátce po spuštění a pak denně, stáhne ji na pozadí a nainstaluje při ukončení aplikace. Připravená aktualizace se ukáže oranžovou tečkou na ikoně a v tooltipu; položka *Aktualizovat na verzi X a restartovat* ji nainstaluje hned. Lze také použít *Zkontrolovat aktualizace* v menu v oznamovací oblasti.
- **Odinstalace**: Nastavení Windows → Aplikace → HeadsetSwitch. Odstraní i autostart a nastavení aplikace.
- **Přechod z `install.ps1`**: `Setup.exe` odstraní starou instalaci v `%LOCALAPPDATA%\Programs\HeadsetSwitch` (ukončí její běžící instanci) a ponechá vybraná sluchátka i volbu autostartu.

## Příkazový řádek a diagnostika

Z příkazové řádky (např. pro zástupce nebo klávesovou zkratku): `HeadsetSwitch.exe --connect` / `--disconnect`.

Diagnostika (vypíše audio endpointy, Bluetooth adresy, baterii a nalezená sluchátka):

```powershell
& "$env:LOCALAPPDATA\HeadsetSwitch\current\HeadsetSwitch.exe" --diag | Out-String
```

## Sestavení ze zdrojů

Potřeba je .NET 11 SDK. Samostatné sestavení do jednoho souboru pro jednu platformu:

```powershell
dotnet publish src/HeadsetSwitch -p:PublishProfile=win-x64    # nebo win-arm64
```

Instalátor a balíčky aktualizací (Velopack, výstup v `releases\<rid>`):

```powershell
scripts\pack.ps1 -Version 1.0.0 [-Rid win-x64|win-arm64]
```

Pro vývoj lze aplikaci dál sestavit a nainstalovat přímo ze zdrojů (do `%LOCALAPPDATA%\Programs\HeadsetSwitch`, s autostartem; volby `-NoAutoStart`, `-NoStart`, `-InstallDir`) a zase odstranit:

```powershell
powershell -ExecutionPolicy Bypass -File scripts\install.ps1
powershell -ExecutionPolicy Bypass -File scripts\uninstall.ps1   # -KeepSettings ponechá nastavení a log
```

Vydání sestavuje GitHub Actions z tagu `v<verze>`.

## Licence

[MIT](LICENSE). Licence přibalených komponent třetích stran jsou v [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) a v nabídce v oznamovací oblasti pod **O aplikaci HeadsetSwitch…**.
