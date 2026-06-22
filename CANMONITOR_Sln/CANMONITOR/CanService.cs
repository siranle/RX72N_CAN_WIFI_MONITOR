using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace CANMONITOR
{
    /// <summary>
    /// Datos de una trama CAN recibida y ya parseada.
    /// </summary>
    public class CanFrame
    {
        public string Timestamp { get; set; } = string.Empty;
        public string CanId { get; set; } = string.Empty;
        public string Data0 { get; set; } = string.Empty;
        public string Data1 { get; set; } = string.Empty;
        public string Data2 { get; set; } = string.Empty;
        public string Data3 { get; set; } = string.Empty;
    }

    /// <summary>
    /// Servidor TCP que recibe tramas CAN de la placa RX72N y las persiste en CSV.
    /// Toda la lógica es idéntica al Program.cs original; sólo se adapta para
    /// ejecutarse en un hilo de fondo y notificar a la UI mediante eventos.
    /// </summary>
    public class CanService
    {
        // ── Expresión regular original ──────────────────────────────────────
        private static readonly Regex CanLineRegex = new Regex(
            @"CAN_ID:\s*0x([0-9A-Fa-f]+)\s*->\s*DATA:\s*([0-9A-Fa-f]{2})\s+([0-9A-Fa-f]{2})\s+([0-9A-Fa-f]{2})\s+([0-9A-Fa-f]{2})",
            RegexOptions.Compiled);

        // ── Eventos para la UI ──────────────────────────────────────────────
        /// <summary>Se dispara cada vez que llega una trama CAN válida.</summary>
        public event Action<CanFrame>? FrameReceived;

        /// <summary>Mensajes de log (estado, errores, avisos).</summary>
        public event Action<string>? StatusChanged;

        // ── Estado interno ─────────────────────────────────────────────────
        private CancellationTokenSource? _cts;
        private StreamWriter? _csvWriter;
        private string _csvPath = string.Empty;
        private TcpListener? _server;
        private TcpClient? _activeClient;

        public bool IsRunning => _cts is { IsCancellationRequested: false };

        // ── API pública ────────────────────────────────────────────────────

        /// <summary>Arranca el servidor TCP en un hilo de fondo.</summary>
        public Task StartAsync(string ip, int port, string csvPath)
        {
            if (IsRunning)
                throw new InvalidOperationException("El servicio ya está en marcha.");

            _csvPath = csvPath;
            _cts = new CancellationTokenSource();

            return Task.Run(() => Run(ip, port, _cts.Token), _cts.Token);
        }

        /// <summary>Detiene el servidor y cierra el fichero CSV.</summary>
        public void Stop()
        {
            _cts?.Cancel();

            // Cerrar la conexión activa (si hay un cliente conectado) para
            // desbloquear inmediatamente el stream.Read() que pueda estar
            // esperando datos. Sin esto, el hilo no se entera de que hay
            // que parar hasta que llega (o falla) el siguiente Read().
            try { _activeClient?.Close(); } catch { /* ya cerrado */ }

            // Por si Stop() se llama mientras seguimos en AcceptTcpClient()
            try { _server?.Stop(); } catch { /* ya detenido */ }
        }

        // ── Lógica TCP (equivalente al Main() original) ────────────────────

        private void Run(string ip, int port, CancellationToken token)
        {
            TcpListener? server = null;

            // Preparar CSV ─────────────────────────────────────────────────
            try
            {
                string? carpeta = Path.GetDirectoryName(_csvPath);
                if (!string.IsNullOrEmpty(carpeta) && !Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                bool archivoNuevo = !File.Exists(_csvPath);
                _csvWriter = new StreamWriter(_csvPath, append: true) { AutoFlush = true };
                if (archivoNuevo)
                    _csvWriter.WriteLine("Timestamp;CAN_ID;Data0;Data1;Data2;Data3");
            }
            catch (Exception ex)
            {
                StatusChanged?.Invoke($"Error al abrir CSV: {ex.Message}");
                return;
            }

            // Servidor TCP ──────────────────────────────────────────────────
            try
            {
                IPAddress localAddr = IPAddress.Parse(ip);
                server = new TcpListener(localAddr, port);
                _server = server;
                server.Start();

                StatusChanged?.Invoke($"Escuchando en {ip}:{port} …");

                // Registrar cancelación para desbloquear AcceptTcpClientAsync
                token.Register(() => server.Stop());

                while (!token.IsCancellationRequested)
                {
                    StatusChanged?.Invoke("Esperando conexión…");

                    TcpClient client;
                    try
                    {
                        client = server.AcceptTcpClient();
                    }
                    catch (SocketException) when (token.IsCancellationRequested)
                    {
                        break; // Stop() llamado → salir limpiamente
                    }

                    StatusChanged?.Invoke("Cliente conectado");
                    _activeClient = client;

                    // KeepAlive (igual que el original) ────────────────────
                    client.Client.SetSocketOption(SocketOptionLevel.Socket,
                        SocketOptionName.KeepAlive, true);
                    client.Client.SetSocketOption(SocketOptionLevel.Tcp,
                        SocketOptionName.TcpKeepAliveTime, 10);
                    client.Client.SetSocketOption(SocketOptionLevel.Tcp,
                        SocketOptionName.TcpKeepAliveInterval, 5);
                    client.Client.SetSocketOption(SocketOptionLevel.Tcp,
                        SocketOptionName.TcpKeepAliveRetryCount, 3);

                    using (client)
                    {
                        NetworkStream stream = client.GetStream();
                        byte[] buffer = new byte[4096];
                        var pending = new StringBuilder();

                        try
                        {
                            int bytesRead;
                            while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) != 0)
                            {
                                if (token.IsCancellationRequested) break;

                                pending.Append(Encoding.ASCII.GetString(buffer, 0, bytesRead));

                                string contenido = pending.ToString();
                                string[] partes = contenido.Split('\n');

                                // Igual que en el original: todas las líneas completas
                                for (int idx = 0; idx < partes.Length - 1; idx++)
                                    ProcesarLinea(partes[idx]);

                                pending.Clear();
                                pending.Append(partes[^1]); // última parte (puede ser incompleta)
                            }

                            if (!token.IsCancellationRequested)
                                StatusChanged?.Invoke("Cliente desconectado (cierre ordenado)");
                        }
                        catch (IOException ex)
                        {
                            // Si la excepción viene de que Stop() cerró el socket a
                            // propósito, no es un error real: simplemente paramos.
                            if (!token.IsCancellationRequested)
                                StatusChanged?.Invoke($"Cliente desconectado (conexión perdida): {ex.Message}");
                        }
                        catch (ObjectDisposedException)
                        {
                            // Mismo caso: el socket se cerró desde Stop() mientras
                            // estaba bloqueado en Read(). Salida limpia, sin log de error.
                        }
                        finally
                        {
                            _activeClient = null;
                        }
                    }
                }
            }
            catch (SocketException ex) when (!token.IsCancellationRequested)
            {
                StatusChanged?.Invoke($"SocketException: {ex.Message}");
            }
            finally
            {
                server?.Stop();
                _server = null;
                _activeClient = null;
                _csvWriter?.Close();
                _csvWriter = null;
                StatusChanged?.Invoke("Servicio detenido");
            }
        }

        // ── Parser de línea (idéntico al original) ─────────────────────────

        private void ProcesarLinea(string linea)
        {
            linea = linea.Trim('\r', '\n', ' ');
            if (linea.Length == 0) return;

            Match match = CanLineRegex.Match(linea);
            if (!match.Success) return;

            string canId = match.Groups[1].Value;
            string d0 = match.Groups[2].Value;
            string d1 = match.Groups[3].Value;
            string d2 = match.Groups[4].Value;
            string d3 = match.Groups[5].Value;

            string ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff",
                                              CultureInfo.InvariantCulture);

            
            try
            {
                _csvWriter?.WriteLine($"{ts};0x{canId};0x{d0};0x{d1};0x{d2};0x{d3}");
            }
            catch (IOException ex)
            {
                StatusChanged?.Invoke($"Error al escribir en el CSV: {ex.Message}");
            }

            
            FrameReceived?.Invoke(new CanFrame
            {
                Timestamp = ts,
                CanId = $"0x{canId}",
                Data0 = $"0x{d0}",
                Data1 = $"0x{d1}",
                Data2 = $"0x{d2}",
                Data3 = $"0x{d3}"
            });
        }
    }
}