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
        
        private const string DefaultFolder =
            @"C:\Users\sirio\Desktop\TFG\RX72N_CAN_WIFI_MONITOR\CANMONITOR_Sln\Tramas_prueba";
        private const string DefaultIp = "192.168.1.131";
        private const int DefaultPort = 80;

        
        private readonly ObservableCollection<CanFrame> _frames = new();

       
        private readonly CanService _service = new();

        
        private static readonly SolidColorBrush BrushIdle = new(Color.FromRgb(0x30, 0x36, 0x3D));
        private static readonly SolidColorBrush BrushListening = new(Color.FromRgb(0xFF, 0xB3, 0x00)); // ámbar
        private static readonly SolidColorBrush BrushConnected = new(Color.FromRgb(0x00, 0xE6, 0x76)); // verde
        private static readonly SolidColorBrush BrushError = new(Color.FromRgb(0xFF, 0x52, 0x52)); // rojo

        public MainWindow()
        {
            InitializeComponent();

            TxtCsvPath.Text = Path.Combine(DefaultFolder, "can_log.csv");
            TxtIp.Text = DefaultIp;
            TxtPort.Text = DefaultPort.ToString();

            
            GridTramas.ItemsSource = _frames;

            _service.FrameReceived += OnFrameReceived;
            _service.StatusChanged += OnStatusChanged;
        }

        

        private async void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            
            string ip = TxtIp.Text.Trim();
            if (!System.Net.IPAddress.TryParse(ip, out _))
            {
                MessageBox.Show("La dirección IP no es válida.", "Error de configuración",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            
            if (!int.TryParse(TxtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("El puerto debe ser un número entre 1 y 65535.", "Error de configuración",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            
            string csvPath = ResolveCsvPath(TxtCsvPath.Text.Trim());
            TxtCsvPath.Text = csvPath; 

            
            SetConnectingState();

            
            try
            {
                await _service.StartAsync(ip, port, csvPath);
            }
            catch (Exception ex)
            {
                OnStatusChanged($"Error al arrancar: {ex.Message}");
                SetStoppedState();
            }

            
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

        
        private void OnFrameReceived(CanFrame frame)
        {
            Dispatcher.Invoke(() =>
            {
                _frames.Add(frame);
                TxtCount.Text = _frames.Count.ToString();

                
                if (_frames.Count > 0)
                    GridTramas.ScrollIntoView(_frames[^1]);

                
                StatusDot.Fill = BrushConnected;
            });
        }

        private void OnStatusChanged(string msg)
        {
            Dispatcher.Invoke(() =>
            {
                TxtStatus.Text = msg;

                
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

        

        private static string ResolveCsvPath(string entrada)
        {
            if (string.IsNullOrWhiteSpace(entrada))
                return Path.Combine(DefaultFolder, "can_log.csv");

            string valor = entrada.Trim();
            bool tieneCarpeta = !string.IsNullOrEmpty(Path.GetDirectoryName(valor));

            if (tieneCarpeta)
            {
                
                if (Directory.Exists(valor) || !Path.HasExtension(valor))
                    valor = Path.Combine(valor, "can_log.csv");
            }
            else
            {
                
                if (!Path.HasExtension(valor))
                    valor += ".csv";

                valor = Path.Combine(DefaultFolder, valor);
            }

            return valor;
        }

       
        protected override void OnClosed(EventArgs e)
        {
            _service.Stop();
            base.OnClosed(e);
        }
    }
}
