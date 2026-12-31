# Analizador CAN remoto

Sistema embebido que captura el tráfico de un bus CAN y lo envía por WiFi a un PC, donde las tramas se ven en tiempo real y se guardan en un archivo CSV.

**Tecnologías:** C · FreeRTOS · CAN 2.0 · TCP/IP · UART · Renesas RX72N y RX63N · ESP32 · C# · .NET 8 · WPF

![Montaje del prototipo: a la izquierda, la placa RX72N con el módulo ESP32; a la derecha, la placa RX63N; abajo, el transceptor CAN que las une](docs/montaje.jpg)

*Prototipo en funcionamiento: pasarela RX72N (izquierda), generador de tramas RX63N (derecha) y transceptor CAN (abajo).*

## Resultados

- **Sin pérdidas en las pruebas finales:** ráfagas de 10, 20 y 50 tramas recibidas completas en el PC ([ver captura](CANMONITOR_Sln/Tramas_prueba/can_log9.csv)).
- **Reconexión automática** si falla el WiFi o el PC, sin reiniciar la placa.
- **Material por 217 €**, IVA incluido, con placas de desarrollo.

## Qué problema resuelve

El bus CAN comunica entre sí los controladores de un coche, un ascensor o una línea de producción. Para diagnosticarlo, lo habitual es desplazarse hasta la máquina y conectar un analizador por cable.

Esta pasarela permite hacer la primera comprobación desde el puesto de trabajo. Si el tráfico es correcto, el bus queda descartado como causa del fallo sin necesidad de desplazarse.

## Cómo funciona

```mermaid
flowchart LR
    A["<b>Placa RX63N</b><br/>Genera tramas de prueba"]
    B["<b>Placa RX72N</b><br/>Recibe y reenvía"]
    C["<b>ESP32</b><br/>Módulo WiFi"]
    D["<b>PC con Windows</b><br/>Muestra y guarda en CSV"]
    A -- "CAN, 500 kbit/s" --> B
    B -- "UART, comandos AT" --> C
    C -- "WiFi, TCP" --> D
```

1. La **RX63N** hace de nodo emisor: al pulsar un botón, envía una ráfaga de 10 a 50 tramas.
2. La **RX72N** es el núcleo del proyecto: captura cada trama por interrupción, la guarda en una cola de FreeRTOS y la envía por WiFi.
3. La **aplicación de PC** hace de servidor TCP: muestra las tramas en una tabla y las escribe en un CSV con fecha y hora.

## Decisiones técnicas

- **Interrupciones en lugar de sondeo.** Con sondeo llegaban entre 5 y 8 de cada 10 tramas; con interrupciones llegan todas.
- **Una cola de FreeRTOS entre el CAN y el WiFi.** La captura no espera a la red, que es más lenta, y las tramas se envían en lotes de hasta 50.
- **Envío TCP con comprobación de bytes.** El firmware repite cada envío hasta completarlo, y así las ráfagas de 50 tramas llegan enteras.

```mermaid
flowchart LR
    I["Interrupción CAN<br/>lee la trama"] --> Q[("Cola FreeRTOS<br/>60 tramas")]
    Q --> T["Tarea TCP<br/>agrupa hasta 50"]
    T --> W["Envío por WiFi"]
```

El código principal está en [`CAN_LAN.c`](RX_Modules/Workspace_RX72N/CAN_LAN/src/CAN_LAN.c). Una máquina de estados gestiona la conexión:

```mermaid
stateDiagram-v2
    state "Sin WiFi" as W
    state "Sin conexión con el PC" as S
    state "Conectado" as C
    [*] --> W
    W --> S: WiFi conectado
    S --> C: conexión TCP abierta
    S --> W: 10 intentos fallidos
    C --> S: error al enviar
```

## La aplicación de PC

[`CANMONITOR`](CANMONITOR_Sln/CANMONITOR) es una aplicación de escritorio en C# y WPF que muestra las tramas en tiempo real y las guarda en CSV. La red funciona en un hilo aparte, así que la ventana no se bloquea, y detecta la desconexión de la placa en unos 25 segundos.

```text
La placa envía:   CAN_ID: 0x1 -> DATA: 00 11 22 33
El PC guarda:     2026-06-22 19:07:18.866;0x1;0x00;0x11;0x22;0x33
```

También hay una versión de consola, [`WIFI_MONITOR`](WIFI_MONITOR-Sol/WIFI_MONITOR).

## Cómo se ha probado

Cada bloque se validó por separado antes de unirlo al resto:

- **Generador:** primero en bucle interno y después con un analizador USB-CAN comercial y SavvyCAN, ajenos al proyecto.
- **Cadena completa:** ráfagas de 10 a 50 tramas, comprobando en el CSV que no faltara ninguna. Cada trama lleva un contador que delata cualquier hueco.
- **Recuperación ante fallos:** contraseña WiFi incorrecta, punto de acceso apagado, PC sin responder y pasarela detenida sin cerrar la conexión.

## Puesta en marcha

<details>
<summary>Requisitos, conexiones y pasos</summary>

**Requisitos**

- Placa RX72N Envision Kit, que ya incluye el ESP32, y placa YRDKRX63N.
- Transceptor CAN SN65HVD230 para la RX72N, que no lleva uno integrado, y cable de par trenzado.
- [e² studio](https://www.renesas.com/en/software-tool/e-studio) con el compilador CC-RX (versión 3.07 en el proyecto de la RX72N).
- PC con Windows y el [SDK de .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0), en la misma red WiFi que la placa.

**Conexiones**

El transceptor se conecta al conector Pmod CN5 de la RX72N:

| Pin de CN5 | Señal | Destino |
|---|---|---|
| 1 | P54, CTX1 | CAN_TX del transceptor |
| 7 | P55, CRX1 | CAN_RX del transceptor |
| 6 | 3,3 V | Alimentación del transceptor |
| 5 y 11 | GND | Uno al transceptor y otro a la RX63N, para compartir referencia |

Las salidas CANH y CANL del transceptor van a los pines J6.1 y J6.3 de la RX63N.

**Pasos**

1. Configurar la red en `CAN_LAN.c`: nombre y contraseña del WiFi en `WIFI_SSID` y `WIFI_PASSWORD`, e IP del PC en `ip_destino`.
2. Importar en e² studio los proyectos [`CAN_LAN`](RX_Modules/Workspace_RX72N/CAN_LAN) y [`CAN_API_Demo_RX63N_RDK`](RX_Modules/Workspace_RX63N/CAN_API_Demo_RX63N_RDK), compilarlos y grabar cada placa.
3. Arrancar la aplicación del PC desde la raíz del repositorio:

   ```bash
   dotnet run --project CANMONITOR_Sln/CANMONITOR
   ```

4. Indicar la IP del PC, el puerto 80 y el archivo CSV de destino, y pulsar **Conectar**. El cortafuegos de Windows debe permitir la conexión entrante.
5. Pulsar **SWITCH 1** en la RX63N para enviar una ráfaga. **SWITCH 2** aumenta el número de tramas de 10 en 10 y **SWITCH 3** lo reduce.

</details>

## Estructura del repositorio

| Carpeta | Contenido |
|---|---|
| [`RX_Modules/Workspace_RX72N`](RX_Modules/Workspace_RX72N/CAN_LAN) | Firmware de la pasarela CAN a WiFi |
| [`RX_Modules/Workspace_RX63N`](RX_Modules/Workspace_RX63N/CAN_API_Demo_RX63N_RDK) | Firmware del nodo emisor de pruebas |
| [`CANMONITOR_Sln`](CANMONITOR_Sln) | Aplicación de escritorio y capturas de prueba |
| [`WIFI_MONITOR-Sol`](WIFI_MONITOR-Sol) | Versión de consola |

## Alcance y posibles mejoras

El sistema es una prueba de concepto. Los siguientes pasos serían:

- Transmitir los 8 bytes de datos de cada trama; ahora se envían los 4 primeros.
- Admitir identificadores extendidos de 29 bits, además de los estándar de 11.
- Cifrar la conexión con TLS.
- Configurar la red sin recompilar el firmware.

## Autoría y código de terceros

**Desarrollo propio:** la aplicación de la RX72N (`CAN_LAN.c`), los dos programas de PC y, en el emisor RX63N, el envío de ráfagas con contador y la selección del número de tramas.

**Código de terceros:** el emisor RX63N parte de la demo CAN de Renesas. El driver del ESP32 es de Renesas, adaptado para que funcionara con el módulo de la placa. Los demás drivers de Renesas y FreeRTOS pertenecen a sus autores y conservan sus licencias.

## Sobre el proyecto

Trabajo de Fin de Grado de **Sirio Randazzo Lecubarri**, Grado en Ingeniería Informática - Ingeniería de Computadores, Universidad de Sevilla, curso 2025/26.

Contacto: [github.com/siranle](https://github.com/siranle)


## Sobre el proyecto

Trabajo de Fin de Grado de **Sirio Randazzo Lecubarri**, Grado en Ingeniería Informática - Ingeniería de Computadores, Universidad de Sevilla, curso 2025/26.

Contacto: [github.com/siranle](https://github.com/siranle)
