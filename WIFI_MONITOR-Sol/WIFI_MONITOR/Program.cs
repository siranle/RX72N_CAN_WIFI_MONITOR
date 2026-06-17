using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

class MyTcpListener
{
    //ruta donde se va a guardar la captura
    private static string csvPath;

  
    //formato de la placa RX72N "CAN_ID: 0x1A3 -> DATA: 01 02 03 04"
    private static readonly Regex canLineRegex = new Regex(
        @"CAN_ID:\s*0x([0-9A-Fa-f]+)\s*->\s*DATA:\s*([0-9A-Fa-f]{2})\s+([0-9A-Fa-f]{2})\s+([0-9A-Fa-f]{2})\s+([0-9A-Fa-f]{2})",
        RegexOptions.Compiled);

    private static StreamWriter csvWriter;

    public static void Main()
    {
        TcpListener server = null;

        //Se pide la ruta para guardar el archivo CSV, si no se introduce nada se guarda en la ruta por defecto
        string carpetaDefecto = @"C:\Users\sirio\Desktop\TFG\RX72N_CAN_WIFI_MONITOR\WIFI_MONITOR-Sol\WIFI_MONITOR\Tramas";
        string defaultPath = Path.Combine(carpetaDefecto, "can_log.csv");
        Console.Write($"Ruta y nombre del archivo CSV (Intro para usar \"{defaultPath}\"): ");
        string entrada = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(entrada))
        {
            csvPath = defaultPath;

            if (!Directory.Exists(carpetaDefecto))
            {
                Directory.CreateDirectory(carpetaDefecto);
            }
        }
        else
        {
            string valor = entrada.Trim();
            bool tieneCarpeta = !string.IsNullOrEmpty(Path.GetDirectoryName(valor));

            if (tieneCarpeta)
            {
                csvPath = valor;

                //si el susuario dio una ruta de carpeta, se guarda el archivo con el nombre por defecto "can_log.csv" dentro de esa carpeta
                if (Directory.Exists(csvPath) || !Path.HasExtension(csvPath))
                {
                    csvPath = Path.Combine(csvPath, "can_log.csv");
                }
            }
            else
            {
                //si el usuario dio solo un nombre de archivo, se guarda en la carpeta por defecto
                if (!Path.HasExtension(valor))
                {
                    valor += ".csv";
                }

                csvPath = Path.Combine(carpetaDefecto, valor);
            }

            // Si la carpeta resultante no existe todavia, la creamos.
            string carpeta = Path.GetDirectoryName(csvPath);
            if (!string.IsNullOrEmpty(carpeta) && !Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }
        }

        Console.WriteLine($"Guardando CSV en: {csvPath}");

        bool archivoNuevo = !File.Exists(csvPath);
        csvWriter = new StreamWriter(csvPath, append: true) { AutoFlush = true };
        if (archivoNuevo)
        {
            csvWriter.WriteLine("Timestamp;CAN_ID;Data0;Data1;Data2;Data3");
        }

        try
        {
            Int32 port = 80;
            IPAddress localAddr = IPAddress.Parse("192.168.1.131");

            server = new TcpListener(localAddr, port);
            server.Start();

            //buffer der lectura
            Byte[] bytes = new Byte[4096];

            while (true)
            {
                Console.Write("Esperando conexion... ");

                using TcpClient client = server.AcceptTcpClient();
                Console.WriteLine("Conectado!");

                // Activamos keepalive para detectar desconexiones abruptas
                client.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
                client.Client.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveTime, 10);
                client.Client.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveInterval, 5);
                client.Client.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveRetryCount, 3);

                NetworkStream stream = client.GetStream();

                // Texto acumulado entre lecturas. Una rafaga puede llegar
                // partida en varios Read(), o varias rafagas pueden llegar
                // juntas en un solo Read().
                StringBuilder acumulado = new StringBuilder();

                try
                {
                    int i;
                    while ((i = stream.Read(bytes, 0, bytes.Length)) != 0)
                    {
                        acumulado.Append(Encoding.ASCII.GetString(bytes, 0, i));

                        string contenido = acumulado.ToString();
                        string[] partes = contenido.Split('\n');

                        //si la trama llega partida en varias lecturas, la ultima parte no se procesa hasta que llegue el resto de la trama
                        for (int idx = 0; idx < partes.Length - 1; idx++)
                        {
                            ProcesarLinea(partes[idx]);
                        }

                        acumulado.Clear();
                        acumulado.Append(partes[partes.Length - 1]);
                    }

                    Console.WriteLine("Cliente desconectado (cierre ordenado).");
                }
                catch (IOException e)
                {
                    //el keepalive detecta que el cliente se ha desconectado de forma abrupta (por ejemplo, si se apaga el dispositivo o se pierde la conexion WiFi)
                    Console.WriteLine("Cliente desconectado (conexion perdida): {0}", e.Message);
                }
            }
        }
        catch (SocketException e)
        {
            Console.WriteLine("SocketException: {0}", e);
        }
        finally
        {
            server?.Stop();
            csvWriter?.Close();
        }

        Console.WriteLine("\nPulsa Intro para salir...");
        Console.Read();
    }

    private static void ProcesarLinea(string linea)
    {
        linea = linea.Trim('\r', '\n', ' ');
        if (linea.Length == 0) return;

        Console.WriteLine("Recibido: {0}", linea);

        Match match = canLineRegex.Match(linea);
        if (match.Success)
        {
            string canId = match.Groups[1].Value;
            string d0 = match.Groups[2].Value;
            string d1 = match.Groups[3].Value;
            string d2 = match.Groups[4].Value;
            string d3 = match.Groups[5].Value;

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);

            csvWriter.WriteLine($"{timestamp};0x{canId};0x{d0};0x{d1};0x{d2};0x{d3}");
        }
        else
        {
            // Linea que no encaja con el formato esperado (mensajes de log,
            // texto de prueba, etc.). No se guarda en el CSV.
        }
    }
}