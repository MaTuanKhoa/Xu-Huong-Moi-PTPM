// Program.cs (ServerApp) – Ctrl+C hoặc lệnh STOP để dừng an toàn
using System.Text;
using System.Text.Json;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Formatter;
using MQTTnet.Protocol;
using ServerApp.Models;

class Program
{
    static async Task Main()
    {
        // Đảm bảo DB sẵn sàng
        using (var init = new AppDbContext())
        {
            Console.WriteLine("[ServerApp] DB ready.");
            await init.Database.EnsureCreatedAsync();
        }

        var dataTopic = "room/temperature";
        var controlTopic = "room/control";

        var factory = new MqttFactory();
        using var client = factory.CreateMqttClient();

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer("52.58.87.164", 1883)
            .WithClientId("server-" + Guid.NewGuid().ToString("N"))
            .WithProtocolVersion(MqttProtocolVersion.V500)
            .Build();

        // Token hủy (Ctrl+C hoặc lệnh điều khiển)
        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (s, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
            Console.WriteLine("Stopping server (Ctrl+C)...");
        };

        // Handler nhận message
        client.ApplicationMessageReceivedAsync += async e =>
        {
            try
            {
                var topic = e.ApplicationMessage.Topic;
                var raw = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment);

                // 1) Xử lý lệnh điều khiển
                if (topic == controlTopic)
                {
                    if (string.Equals(raw.Trim(), "STOP", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("[Control] STOP received → shutting down...");
                        cts.Cancel();
                    }
                    return; // không ghi control vào DB
                }

                // 2) Xử lý dữ liệu
                using var parsed = JsonDocument.Parse(raw);
                var root = parsed.RootElement;

                double value;
                DateTimeOffset timestamp = DateTimeOffset.UtcNow;

                switch (root.ValueKind)
                {
                    case JsonValueKind.Object:
                        // {"value": 25.3, "timestamp": "2025-09-04T07:07:15Z"}
                        value = root.GetProperty("value").GetDouble();
                        if (root.TryGetProperty("timestamp", out var ts) && ts.ValueKind == JsonValueKind.String)
                            timestamp = ts.GetDateTimeOffset();
                        break;

                    case JsonValueKind.Number:
                        // 25.3
                        value = root.GetDouble();
                        break;

                    case JsonValueKind.String:
                        // "25.3"
                        if (!double.TryParse(root.GetString(),
                                             System.Globalization.NumberStyles.Any,
                                             System.Globalization.CultureInfo.InvariantCulture,
                                             out value))
                            throw new FormatException("Payload string is not a number.");
                        break;

                    default:
                        throw new FormatException($"Unsupported JSON kind: {root.ValueKind}");
                }

                using var db = new AppDbContext();
                db.Readings.Add(new TemperatureReading { Value = value, Timestamp = timestamp });
                await db.SaveChangesAsync();

                Console.WriteLine($"Saved: {timestamp:u} -> {value}°C");
            }
            catch (Exception ex)
            {
                var bad = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment);
                Console.WriteLine($"Parse/Save error: {ex.Message}\nPayload: {bad}\n");
            }
        };

        // Kết nối
        await client.ConnectAsync(options, cts.Token);

        // 🧹 Clear retained cho cả 2 topic (tránh dữ liệu rác)
        foreach (var t in new[] { dataTopic, controlTopic })
        {
            var clearMsg = new MqttApplicationMessageBuilder()
                .WithTopic(t)
                .WithPayload(Array.Empty<byte>())
                .WithRetainFlag()
                .Build();
            await client.PublishAsync(clearMsg, cts.Token);
        }

        // Subscribe data + control
        await client.SubscribeAsync(dataTopic, MqttQualityOfServiceLevel.AtLeastOnce, cts.Token);
        await client.SubscribeAsync(controlTopic, MqttQualityOfServiceLevel.AtLeastOnce, cts.Token);
        Console.WriteLine("Server subscribed. Press Ctrl+C or publish 'STOP' to room/control.");

        try
        {
            await Task.Delay(Timeout.Infinite, cts.Token);
        }
        catch (TaskCanceledException) { /* normal shutdown */ }
        finally
        {
            try { await client.UnsubscribeAsync(dataTopic, CancellationToken.None); } catch { }
            try { await client.UnsubscribeAsync(controlTopic, CancellationToken.None); } catch { }
            try { await client.DisconnectAsync(); } catch { }
            Console.WriteLine("Server stopped.");
        }
    }
}
