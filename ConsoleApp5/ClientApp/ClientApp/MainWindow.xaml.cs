using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Formatter;

namespace ClientApp
{
    public partial class MainWindow : Window
    {
        // Record lưu dữ liệu
        record Reading(int Id, DateTimeOffset Timestamp, double Value);

        readonly HttpClient _http = new() { BaseAddress = new Uri("http://localhost:5000") }; // Web API
        readonly List<Reading> _buffer = new();

        public MainWindow()
        {
            InitializeComponent();
            _ = InitMqttRealtime(); // kết nối MQTT realtime
        }

        // Gọi Web API để lấy dữ liệu lịch sử
        private async void Load_Click(object sender, RoutedEventArgs e)
        {
            var from = FromDate.SelectedDate?.Date ?? DateTime.Today;
            var to = (ToDate.SelectedDate?.Date ?? DateTime.Today).AddDays(1);

            // Nếu người dùng chọn nhầm khoảng thời gian
            if (from >= to)
            {
                MessageBox.Show("Khoảng thời gian không hợp lệ (From phải < To).");
                return;
            }

            var fromStr = Uri.EscapeDataString(new DateTimeOffset(from).ToString("O"));
            var toStr = Uri.EscapeDataString(new DateTimeOffset(to).ToString("O"));
            var url = $"/readings?from={fromStr}&to={toStr}";

            try
            {
                // Dùng GetAsync để đọc body lỗi khi status != 2xx
                var resp = await _http.GetAsync(url);
                var body = await resp.Content.ReadAsStringAsync();

                if (!resp.IsSuccessStatusCode)
                {
                    MessageBox.Show($"API lỗi {(int)resp.StatusCode} {resp.StatusCode}\n{body}");
                    return;
                }

                var list = System.Text.Json.JsonSerializer.Deserialize<List<Reading>>(
                    body, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (list is null) return;

                _buffer.Clear();
                _buffer.AddRange(list);
                RenderPlot();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gọi API thất bại: " + ex.Message);
            }
        }
        private bool _realtimeTextEnabled = false;
        private void RealtimeTextButton_Click(object sender, RoutedEventArgs e)
        {
            _realtimeTextEnabled = !_realtimeTextEnabled;

            RealtimeTextButton.Content = _realtimeTextEnabled
                ? "Tắt realtime text"
                : "Bật realtime text";

            if (!_realtimeTextEnabled)
            {
                // Nếu tắt thì reset text cho rõ ràng
                RealtimeTextBlock.Text = "Nhiệt độ: -- °C";
            }
        }




        // Đăng ký MQTT để nhận dữ liệu realtime
        private async Task InitMqttRealtime()
        {
            var factory = new MqttFactory();
            var client = factory.CreateMqttClient();

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer("52.58.87.164", 1883) // Broker demo
                .WithClientId("client-" + Guid.NewGuid().ToString("N"))
                .WithProtocolVersion(MqttProtocolVersion.V500)
                .Build();

            client.ApplicationMessageReceivedAsync += e =>
            {
                try
                {
                    var json = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment);
                    var doc = JsonDocument.Parse(json).RootElement;

                    var value = doc.GetProperty("value").GetDouble();
                    var ts = doc.TryGetProperty("timestamp", out var t)
                        ? t.GetDateTimeOffset()
                        : DateTimeOffset.UtcNow;

                    var reading = new Reading(0, ts, value);

                    // cập nhật UI trên Dispatcher
                    Dispatcher.Invoke(() =>
                    {
                        // cập nhật dữ liệu cho biểu đồ
                        _buffer.Add(reading);
                        RenderPlot();

                        // nếu đang bật realtime text thì hiển thị dạng chữ
                        if (_realtimeTextEnabled)
                        {
                            RealtimeTextBlock.Text =
                                $"Nhiệt độ: {reading.Value:F2} °C lúc {reading.Timestamp.LocalDateTime:HH:mm:ss}";
                        }
                    });
                }
                catch
                {
                    // bỏ qua lỗi parse
                }

                return Task.CompletedTask;
            };

            await client.ConnectAsync(options);
            await client.SubscribeAsync("room/temperature");
        }

        // Vẽ lại biểu đồ
        private void RenderPlot()
        {
            var xs = _buffer
                .OrderBy(x => x.Timestamp)
                .Select(x => x.Timestamp.DateTime.ToOADate()) // ✅ chuyển sang DateTime trước
                .ToArray();

            var ys = _buffer
                .OrderBy(x => x.Timestamp)
                .Select(x => x.Value)
                .ToArray();

            Plot.Plot.Clear();
            Plot.Plot.Add.Scatter(xs, ys);
            Plot.Plot.Axes.DateTimeTicksBottom();
            Plot.Plot.Title("Room Temperature (°C)");
            Plot.Plot.YLabel("°C");
            Plot.Plot.XLabel("Time");
            Plot.Refresh();
        }

    }
}
