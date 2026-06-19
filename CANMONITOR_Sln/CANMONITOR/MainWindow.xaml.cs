using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Media;

namespace CANMONITOR
{
    public partial class MainWindow : Window
    {
        // ── Valores por defecto (mismos que el Program.cs original) ────────
        private const string DefaultFolder =
            @"C:\Users\sirio\Desktop\TFG\RX72N_CAN_WIFI_MONITOR\CANMONITOR_Sln\Tramas_prueba";
        private const string DefaultIp = "192.168.1.131";
        private const int DefaultPort = 80;

        // ── Modelo de datos para la tabla ───────────────────────────────────
        private readonly ObservableCollection<CanFrame> _frames = new();

        // ── Servicio TCP/CSV ────────────────────────────────────────────────
        private readonly CanService _service = new();

        // ── Colores de estado ───────────────────────────────────────────────
        private static readonly SolidColorBrush BrushIdle = new(Color.FromRgb(0x30, 0x36, 0x3D));
        private static readonly SolidColorBrush BrushListening = new(Color.FromRgb(0xFF, 0xB3, 0x00)); // ámbar
        private static readonly SolidColorBrush BrushConnected = new(Color.FromRgb(0x00, 0xE6, 0x76)); // verde
        private static readonly SolidColorBrush BrushError = new(Color.FromRgb(0xFF, 0x52, 0x52)); // rojo

        public MainWindow()
        {
            InitializeComponent();

            // Valores por defecto en los campos
            TxtCsvPath.Text = Path.Combine(DefaultFolder, "can_log.csv");
            TxtIp.Text = DefaultIp;
            TxtPort.Text = DefaultPort.ToString();

            // Enlazar la colección con el DataGrid
            GridTramas.ItemsSource = _frames;

            // Suscribirse a los eventos del servicio
            _service.FrameReceived += OnFrameReceived;
            _service.StatusChanged += OnStatusChanged;
        }

        // ══════════════════════════════════════════════════════════════════
        // EVENTOS DE BOTONES
        // ══════════════════════════════════════════════════════════════════

        private async void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            // ── Validar IP ─────────────────────────────────────────────────
            string ip = TxtIp.Text.Trim();
            if (!System.Net.IPAddress.TryParse(ip, out _))
            {
                MessageBox.Show("La dirección IP no es válida.", "Error de configuración",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // ── Validar puerto ─────────────────────────────────────────────
            if (!int.TryParse(TxtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("El puerto debe ser un número entre 1 y 65535.", "Error de configuración",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // ── Resolver ruta CSV (misma lógica que el Program.cs original) ─
            string csvPath = ResolveCsvPath(TxtCsvPath.Text.Trim());
            TxtCsvPath.Text = csvPath; // mostrar la ruta resuelta

            // ── Actualizar UI ──────────────────────────────────────────────
            SetConnectingState();

            // ── Arrancar servicio en background ────────────────────────────
            try
            {
                await _service.StartAsync(ip, port, csvPath);
            }
            catch (Exception ex)
            {
                OnStatusChanged($"Error al arrancar: {ex.Message}");
                SetStoppedState();
            }

            // Al llegar aquí el servicio ha terminado (cliente desconectado o Stop())
            SetStoppedState();
        }

        private void BtnDisconnect_Click(object sender, RoutedEventArgs e)
        {
            _service.Stop();
        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog
            {
                Title = "Seleccionar archivo CSV",
                Filter = "CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*",
                DefaultExt = ".csv",
                FileName = "can_log.csv",
                InitialDirectory = Directory.Exists(DefaultFolder) ? DefaultFolder
                                    : Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (dlg.ShowDialog() == true)
                TxtCsvPath.Text = dlg.FileName;
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            _frames.Clear();
            TxtCount.Text = "0";
        }

        // ══════════════════════════════════════════════════════════════════
        // CALLBACKS DEL SERVICIO  (se llaman desde hilo de fondo → Dispatcher)
        // ══════════════════════════════════════════════════════════════════

        private void OnFrameReceived(CanFrame frame)
        {
            Dispatcher.Invoke(() =>
            {
                _frames.Add(frame);
                TxtCount.Text = _frames.Count.ToString();

                // Auto-scroll a la última trama
                if (_frames.Count > 0)
                    GridTramas.ScrollIntoView(_frames[^1]);

                // Indicador verde "conectado y recibiendo"
                StatusDot.Fill = BrushConnected;
            });
        }

        private void OnStatusChanged(string msg)
        {
            Dispatcher.Invoke(() =>
            {
                TxtStatus.Text = msg;

                // Actualizar indicador según el mensaje
                if (msg.StartsWith("Escuchando") || msg.StartsWith("Esperando"))
                {
                    StatusDot.Fill = BrushListening;
                    TxtStatus.Foreground = new SolidColorBrush(Color.FromRgb(0xFF, 0xB3, 0x00));
                }
                else if (msg.StartsWith("Cliente conectado"))
                {
                    StatusDot.Fill = BrushConnected;
                    TxtStatus.Foreground = new SolidColorBrush(Color.FromRgb(0x00, 0xE6, 0x76));
                }
                else if (msg.StartsWith("Error") || msg.StartsWith("Socket"))
                {
                    StatusDot.Fill = BrushError;
                    TxtStatus.Foreground = new SolidColorBrush(Color.FromRgb(0xFF, 0x52, 0x52));
                }
                else
                {
                    StatusDot.Fill = BrushIdle;
                    TxtStatus.Foreground = new SolidColorBrush(Color.FromRgb(0x8B, 0x94, 0x9E));
                }
            });
        }

        // ══════════════════════════════════════════════════════════════════
        // HELPERS DE ESTADO UI
        // ══════════════════════════════════════════════════════════════════

        private void SetConnectingState()
        {
            BtnConnect.IsEnabled = false;
            BtnDisconnect.IsEnabled = true;
            TxtIp.IsEnabled = false;
            TxtPort.IsEnabled = false;
            TxtCsvPath.IsEnabled = false;
            BtnBrowse.IsEnabled = false;
        }

        private void SetStoppedState()
        {
            Dispatcher.Invoke(() =>
            {
                BtnConnect.IsEnabled = true;
                BtnDisconnect.IsEnabled = false;
                TxtIp.IsEnabled = true;
                TxtPort.IsEnabled = true;
                TxtCsvPath.IsEnabled = true;
                BtnBrowse.IsEnabled = true;
                StatusDot.Fill = BrushIdle;
                TxtStatus.Foreground = new SolidColorBrush(Color.FromRgb(0x8B, 0x94, 0x9E));
            });
        }

        // ══════════════════════════════════════════════════════════════════
        // RESOLUCIÓN DE RUTA CSV  (lógica idéntica al Program.cs original)
        // ══════════════════════════════════════════════════════════════════

        private static string ResolveCsvPath(string entrada)
        {
            if (string.IsNullOrWhiteSpace(entrada))
                return Path.Combine(DefaultFolder, "can_log.csv");

            string valor = entrada.Trim();
            bool tieneCarpeta = !string.IsNullOrEmpty(Path.GetDirectoryName(valor));

            if (tieneCarpeta)
            {
                // Si es una carpeta existente o no tiene extensión → añadir nombre por defecto
                if (Directory.Exists(valor) || !Path.HasExtension(valor))
                    valor = Path.Combine(valor, "can_log.csv");
            }
            else
            {
                // Solo nombre de archivo → guardar en carpeta por defecto
                if (!Path.HasExtension(valor))
                    valor += ".csv";

                valor = Path.Combine(DefaultFolder, valor);
            }

            return valor;
        }

        // ══════════════════════════════════════════════════════════════════
        // CIERRE DE VENTANA
        // ══════════════════════════════════════════════════════════════════

        protected override void OnClosed(EventArgs e)
        {
            _service.Stop();
            base.OnClosed(e);
        }
    }
}
