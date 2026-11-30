# AirPodOnOff

Malá aplikace v oznamovací oblasti Windows (u hodin), která jedním klikem připojí nebo odpojí spárované AirPody (nebo jiná Bluetooth sluchátka) a ikonou ukazuje jejich stav.

| Ikona | Stav |
|---|---|
| sluchátka + zelená tečka | připojeno |
| šedá sluchátka | odpojeno |
| oranžová tečka | připojuji / odpojuji |
| červená tečka | žádné spárované Bluetooth audio zařízení |

## Ovládání

- **Levý klik**: připojit / odpojit
- **Pravý klik**: menu se stavem, baterií (L / P / pouzdro), výběrem zařízení, *Spouštět po přihlášení* a *Ukončit*

## Jak to funguje

- Připojení používá stejný mechanismus jako tlačítko *Připojit* v Nastavení Windows: KS vlastnost `KSPROPERTY_ONESHOT_RECONNECT` / `DISCONNECT` na Bluetooth audio filtru (přes Core Audio `IDeviceTopology` → `IKsControl`). **Nevyžaduje admin práva.**
- Stav se sleduje přes `IMMNotificationClient` (okamžitě) a každých 30 s pro jistotu.
- Baterie se čte z BLE advertisementů, které AirPody vysílají (Apple proximity pairing, krok 10 %). Je to jen orientační údaj a zobrazí se, jen když jsou AirPody vyndané z pouzdra a připojené.
- Nastavení je v `HKCU\Software\AirPodOnOff`, autostart v `HKCU\...\CurrentVersion\Run`. Log je v `%LOCALAPPDATA%\AirPodOnOff\log.txt`.

AirPody musí být s počítačem **jednou spárované** v Nastavení → Bluetooth a zařízení. Aplikace je jen připojuje, nepáruje.

## Instalace

Potřeba je .NET 10 SDK (nebo novější). Admin práva potřeba nejsou, vše se instaluje jen pro aktuálního uživatele.

```powershell
powershell -ExecutionPolicy Bypass -File scripts\install.ps1
```

Skript:

1. zkontroluje .NET SDK,
2. ukončí běžící instanci,
3. sestaví aplikaci do `%LOCALAPPDATA%\Programs\AirPodOnOff`,
4. zapne spouštění po přihlášení,
5. aplikaci spustí. Ta si sama jednou připne ikonu vedle hodin, aby nebyla schovaná pod šipkou **^**.

Stejným příkazem se aplikace i **aktualizuje** na aktuální zdrojáky.

Volby: `-NoAutoStart` (bez autostartu), `-NoStart` (jen nainstalovat), `-InstallDir <cesta>`.

### Odinstalace

```powershell
powershell -ExecutionPolicy Bypass -File scripts\uninstall.ps1
```

Smaže aplikaci, autostart, nastavení i log. S `-KeepSettings` ponechá nastavení a log.

### Ruční sestavení

```powershell
dotnet publish src/AirPodOnOff -c Release -o "$env:LOCALAPPDATA\Programs\AirPodOnOff"
```

Z příkazové řádky (např. pro zástupce nebo klávesovou zkratku): `AirPodOnOff.exe --connect` / `--disconnect`.

Diagnostika (vypíše audio endpointy a nalezená BT zařízení):

```powershell
& "$env:LOCALAPPDATA\Programs\AirPodOnOff\AirPodOnOff.exe" --diag | Out-String
```
