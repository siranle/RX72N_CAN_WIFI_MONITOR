# Remote CAN Bus Analyzer

[Español](README.md) · **English**

Embedded system that captures the traffic on a CAN bus and sends it over WiFi to a PC, where frames are displayed in real time and saved to a CSV file.

**Technologies:** C · FreeRTOS · CAN 2.0 · TCP/IP · UART · Renesas RX72N and RX63N · ESP32 · C# · .NET 8 · WPF

![Prototype setup: on the left, the RX72N board with its ESP32 module; on the right, the RX63N board; at the bottom, the CAN transceiver that links them](docs/montaje.jpg)

*Working prototype: RX72N gateway (left), RX63N frame generator (right) and CAN transceiver (bottom).*

## Results

- **No frames lost in the final tests:** bursts of 10, 20 and 50 frames were received in full on the PC ([see capture](CANMONITOR_Sln/Tramas_prueba/can_log9.csv)).
- **Automatic reconnection** if the WiFi or the PC goes down, without restarting the board.
- **€217 in materials**, VAT included, using development boards.

## The problem it solves

The CAN bus connects the controllers inside a car, a lift or a production line. Diagnosing it usually means going to the machine and plugging in a wired analyzer.

This gateway makes it possible to run the first check from a desk. If the traffic looks correct, the bus can be ruled out as the cause of the fault without a trip to the machine.

## How it works

```mermaid
flowchart LR
    A["<b>RX63N board</b><br/>Generates test frames"]
    B["<b>RX72N board</b><br/>Receives and forwards"]
    C["<b>ESP32</b><br/>WiFi module"]
    D["<b>Windows PC</b><br/>Displays and saves to CSV"]
    A -- "CAN, 500 kbit/s" --> B
    B -- "UART, AT commands" --> C
    C -- "WiFi, TCP" --> D
```

1. The **RX63N** is the transmitting node: at the press of a button, it sends a burst of 10 to 50 frames.
2. The **RX72N** is the core of the project: it captures each frame by interrupt, stores it in a FreeRTOS queue and sends it over WiFi.
3. The **PC application** is the TCP server: it shows the frames in a table and writes them to a CSV file with date and time.

## Technical decisions

- **Interrupts instead of polling.** With polling, only 5 to 8 out of every 10 frames arrived; with interrupts, all of them do.
- **A FreeRTOS queue between CAN and WiFi.** Capture does not wait for the network, which is slower, and frames are sent in batches of up to 50.
- **TCP sending with a byte count check.** The firmware repeats each send until every byte is out, so 50-frame bursts arrive complete.

```mermaid
flowchart LR
    I["CAN interrupt<br/>reads the frame"] --> Q[("FreeRTOS queue<br/>60 frames")]
    Q --> T["TCP task<br/>batches up to 50"]
    T --> W["Sent over WiFi"]
```

The main code is in [`CAN_LAN.c`](RX_Modules/Workspace_RX72N/CAN_LAN/src/CAN_LAN.c). A state machine manages the connection:

```mermaid
stateDiagram-v2
    state "No WiFi" as W
    state "No connection to the PC" as S
    state "Connected" as C
    [*] --> W
    W --> S: WiFi connected
    S --> C: TCP connection open
    S --> W: 10 failed attempts
    C --> S: send error
```

## The PC application

[`CANMONITOR`](CANMONITOR_Sln/CANMONITOR) is a desktop application written in C# and WPF that displays the frames in real time and saves them to CSV. Networking runs on a separate thread, so the window never freezes, and a disconnected board is detected in about 25 seconds.

```text
The board sends:   CAN_ID: 0x1 -> DATA: 00 11 22 33
The PC saves:      2026-06-22 19:07:18.866;0x1;0x00;0x11;0x22;0x33
```

There is also a console version, [`WIFI_MONITOR`](WIFI_MONITOR-Sol/WIFI_MONITOR).

## How it was tested

Each block was validated on its own before being connected to the rest:

- **Generator:** first in internal loopback, then with a commercial USB-CAN analyzer and SavvyCAN, both independent of the project.
- **Full chain:** bursts of 10 to 50 frames, checking in the CSV that none was missing. Each frame carries a counter that reveals any gap.
- **Fault recovery:** wrong WiFi password, access point switched off, PC not responding, and gateway stopped without closing the connection.

## Getting started

<details>
<summary>Requirements, wiring and steps</summary>

**Requirements**

- RX72N Envision Kit board, which already includes the ESP32, and YRDKRX63N board.
- SN65HVD230 CAN transceiver for the RX72N, which has none on board, and twisted-pair cable.
- [e² studio](https://www.renesas.com/en/software-tool/e-studio) with the CC-RX compiler (version 3.07 in the RX72N project).
- Windows PC with the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), on the same WiFi network as the board.

**Wiring**

The transceiver connects to the CN5 Pmod connector on the RX72N:

| CN5 pin | Signal | Destination |
|---|---|---|
| 1 | P54, CTX1 | Transceiver CAN_TX |
| 7 | P55, CRX1 | Transceiver CAN_RX |
| 6 | 3.3 V | Transceiver power supply |
| 5 and 11 | GND | One to the transceiver and one to the RX63N, for a common reference |

The transceiver's CANH and CANL outputs go to pins J6.1 and J6.3 on the RX63N.

**Steps**

1. Set up the network in `CAN_LAN.c`: WiFi name and password in `WIFI_SSID` and `WIFI_PASSWORD`, and the PC's IP address in `ip_destino`.
2. Import the [`CAN_LAN`](RX_Modules/Workspace_RX72N/CAN_LAN) and [`CAN_API_Demo_RX63N_RDK`](RX_Modules/Workspace_RX63N/CAN_API_Demo_RX63N_RDK) projects into e² studio, build them and flash each board.
3. Start the PC application from the root of the repository:

   ```bash
   dotnet run --project CANMONITOR_Sln/CANMONITOR
   ```

4. Enter the PC's IP address, port 80 and the destination CSV file, then click **Conectar** (Connect). The application's interface is in Spanish. Windows Firewall must allow the incoming connection.
5. Press **SWITCH 1** on the RX63N to send a burst. **SWITCH 2** increases the number of frames in steps of 10, and **SWITCH 3** decreases it.

</details>

## Repository structure

| Folder | Contents |
|---|---|
| [`RX_Modules/Workspace_RX72N`](RX_Modules/Workspace_RX72N/CAN_LAN) | CAN-to-WiFi gateway firmware |
| [`RX_Modules/Workspace_RX63N`](RX_Modules/Workspace_RX63N/CAN_API_Demo_RX63N_RDK) | Test transmitter firmware |
| [`CANMONITOR_Sln`](CANMONITOR_Sln) | Desktop application and test captures |
| [`WIFI_MONITOR-Sol`](WIFI_MONITOR-Sol) | Console version |

## Scope and possible improvements

The system is a proof of concept. The next steps would be:

- Forward all 8 data bytes of each frame; it currently sends the first 4.
- Support 29-bit extended identifiers as well as the standard 11-bit ones.
- Encrypt the connection with TLS.
- Configure the network without rebuilding the firmware.

## Authorship and third-party code

**Own work:** the RX72N application (`CAN_LAN.c`), both PC programs and, on the RX63N transmitter, the frame bursts with a counter and the selection of the number of frames.

**Third-party code:** the RX63N transmitter is based on the Renesas CAN demo. The ESP32 driver is from Renesas, adapted to work with the module on the board. The other Renesas drivers and FreeRTOS belong to their authors and keep their licenses.

## About the project

Bachelor's thesis by **Sirio Randazzo Lecubarri**, Degree in Computer Engineering (*Grado en Ingeniería Informática - Ingeniería de Computadores*), University of Seville, academic year 2025/26.

Contact: [github.com/siranle](https://github.com/siranle)
