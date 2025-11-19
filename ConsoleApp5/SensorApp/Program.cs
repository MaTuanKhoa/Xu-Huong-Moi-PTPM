// Program.cs (SensorApp) – Ctrl+C dừng an toàn + STOP + Last Will + auto-reconnect
using System.Text;
using System.Text.Json;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Formatter;
using MQTTnet.Protocol;

class Program
{
    static async Task Main()
    {
        var dataTopic = "room/temperature";
        var controlTopic = "room/control";
        var statusTopic = "room/status";

        var factory = new MqttFactory();
        using var client = factory.CreateMqttClient();

        // Last Will: nếu sensor rớt đột ngột, broker sẽ phát SENSOR_OFFLINE
        var options = new MqttClientOptionsBuilder()
            .WithTcpServer("52.58.87.164", 1883)
            .WithClientId("sensor-" + Guid.NewGuid().ToString("N"))
            .WithProtocolVersion(MqttProtocolVersion.V500)
            .WithWillTopic(statusTopic)
            .WithWillPayload("SENSOR_OFFLINE")
            .WithWillQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
            .Build();

        // Auto-reconnect đơn giản
        client.DisconnectedAsync += async e =>
        {
            Console.WriteLine($"[Sensor] Disconnected: {e.Reason}. Reconnecting in 2s...");
            await Task.Delay(2000);
            try { await client.ConnectAsync(options); Console.WriteLine("[Sensor] Reconnected."); }
            catch { Console.WriteLine("[Sensor] Reconnect failed, will retry..."); }
        };

        while (!client.IsConnected)
        {
            try
            {
                Console.WriteLine("[Sensor] Connecting to MQTT...");
                await client.ConnectAsync(options, CancellationToken.None);
                Console.WriteLine("[Sensor] Connected.");
            }
            catch (OperationCanceledException ex)
            {
                Console.WriteLine("[Sensor] Connect canceled/timeout: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Sensor] Connect failed: " + ex.Message);
            }

            if (!client.IsConnected)
            {
                Console.WriteLine("[Sensor] Retry in 2s...");
                await Task.Delay(2000);
            }
        }


        // Đánh dấu ONLINE (khác với Last Will)
        var onlineMsg = new MqttApplicationMessageBuilder()
            .WithTopic(statusTopic)
            .WithPayload("SENSOR_ONLINE")
            .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
            .WithRetainFlag()
            .Build();
        await client.PublishAsync(onlineMsg);

        var rnd = new Random();

        // Token hủy bằng Ctrl+C
        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (s, e) =>
        {
            e.Cancel = true; // không thoát đột ngột, cho phép cleanup
            cts.Cancel();
            Console.WriteLine("Stopping sensor...");
        };

        Console.WriteLine("Sensor started. Press Ctrl+C to stop.");

        try
        {
            while (!cts.Token.IsCancellationRequested)
            {
                var reading = new
                {
                    value = Math.Round(20 + rnd.NextDouble() * 10, 2), // 20–30 °C
                    timestamp = DateTimeOffset.UtcNow
                };

                var payload = JsonSerializer.Serialize(reading);
                var msg = new MqttApplicationMessageBuilder()
                    .WithTopic(dataTopic)
                    .WithPayload(Encoding.UTF8.GetBytes(payload))
                    .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                    .Build();

                await client.PublishAsync(msg, cts.Token);
                Console.WriteLine($"Published: {payload}");

                await Task.Delay(TimeSpan.FromSeconds(5), cts.Token);
            }
        }
        catch (TaskCanceledException)
        {
            // Bị hủy bởi Ctrl+C – bỏ qua
        }

        // Tuỳ chọn: gửi STOP để yêu cầu Server tắt
        try
        {
            var stopMsg = new MqttApplicationMessageBuilder()
                .WithTopic(controlTopic)
                .WithPayload("STOP")
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .Build();
            await client.PublishAsync(stopMsg);
            Console.WriteLine("Sent STOP to room/control.");
        }
        catch { /* ignore */ }

        // Cập nhật trạng thái trước khi ngắt kết nối
        try
        {
            var offlineMsg = new MqttApplicationMessageBuilder()
                .WithTopic(statusTopic)
                .WithPayload("SENSOR_OFFLINE")
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .WithRetainFlag()
                .Build();
            await client.PublishAsync(offlineMsg);
        }
        catch { /* ignore */ }

        await client.DisconnectAsync();
        Console.WriteLine("Sensor stopped.");
    }
}
