# HeadsetSwitch

[English](README.md) | **Čeština**

Malá aplikace v oznamovací oblasti Windows (u hodin), která jedním klikem připojí nebo odpojí spárovaná Bluetooth sluchátka (AirPods, Logitech, Sony, Jabra, Bose…) a ikonou ukazuje jejich stav.

| Ikona | Stav |
|---|---|
| sluchátka + zelená tečka | připojeno |
| šedá sluchátka | odpojeno |
| oranžová tečka | připojuji / odpojuji |
| červená tečka | žádná spárovaná Bluetooth sluchátka |

## Ovládání

- **Levý klik**: připojit / odpojit
- **Pravý klik**: menu se stavem, baterií, výběrem sluchátek, *Spouštět po přihlášení* a *Ukončit*

Když je spárovaných sluchátek víc, vyberou se naposledy zvolená, jinak právě připojená, jinak první v seznamu.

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

Potřeba je .NET 11 SDK (nebo novější). Admin práva potřeba nejsou, vše se instaluje jen pro aktuálního uživatele.

```powershell
powershell -ExecutionPolicy Bypass -File scripts\install.ps1
```

Skript:

1. zkontroluje .NET SDK,
2. ukončí běžící instanci,
3. odstraní starou verzi pod názvem *AirPodOnOff*, pokud je nainstalovaná (vybraná sluchátka převezme),
4. sestaví aplikaci do `%LOCALAPPDATA%\Programs\HeadsetSwitch`,
5. zapne spouštění po přihlášení,
6. aplikaci spustí. Ta si sama jednou připne ikonu vedle hodin, aby nebyla schovaná pod šipkou **^**.

Stejným příkazem se aplikace i **aktualizuje** na aktuální zdrojáky.

Volby: `-NoAutoStart` (bez autostartu), `-NoStart` (jen nainstalovat), `-InstallDir <cesta>`.

### Odinstalace

```powershell
powershell -ExecutionPolicy Bypass -File scripts\uninstall.ps1
```

Smaže aplikaci, autostart, nastavení i log. S `-KeepSettings` ponechá nastavení a log.

### Ruční sestavení

```powershell
dotnet publish src/HeadsetSwitch -c Release -o "$env:LOCALAPPDATA\Programs\HeadsetSwitch"
```

Z příkazové řádky (např. pro zástupce nebo klávesovou zkratku): `HeadsetSwitch.exe --connect` / `--disconnect`.

Diagnostika (vypíše audio endpointy, Bluetooth adresy, baterii a nalezená sluchátka):

```powershell
& "$env:LOCALAPPDATA\Programs\HeadsetSwitch\HeadsetSwitch.exe" --diag | Out-String
```

## Licence

[MIT](LICENSE)
