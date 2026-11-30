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

## Sestavení

Potřeba je .NET 10 SDK.

Instalace / aktualizace (běžící instanci je třeba nejdřív ukončit):

```powershell
Get-Process AirPodOnOff -ErrorAction SilentlyContinue | Stop-Process
dotnet publish src/AirPodOnOff -c Release -o "$env:LOCALAPPDATA\Programs\AirPodOnOff"
& "$env:LOCALAPPDATA\Programs\AirPodOnOff\AirPodOnOff.exe"
```

Z příkazové řádky (např. pro zástupce nebo klávesovou zkratku): `AirPodOnOff.exe --connect` / `--disconnect`.

Diagnostika (vypíše audio endpointy a nalezená BT zařízení):

```powershell
& "$env:LOCALAPPDATA\Programs\AirPodOnOff\AirPodOnOff.exe" --diag | Out-String
```
