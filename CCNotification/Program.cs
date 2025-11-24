using CommunityToolkit.WinUI.Notifications;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Windows.ApplicationModel.Background;
using Windows.UI.Notifications;

namespace CCNotification
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string rawInput;

                // In debug mode, read from a dummy file
#if DEBUG
                if (args.Length > 0 && File.Exists(args[0]))
                {
                    // If a file path is specified in command-line arguments
                    rawInput = File.ReadAllText(args[0]);
                    Console.WriteLine($"Debug mode: Loaded from {args[0]}");
                }
                else
                {
                    // Use the default test file
                    string defaultTestFile = Path.Combine(AppContext.BaseDirectory, "test-notification.json");
                    if (File.Exists(defaultTestFile))
                    {
                        rawInput = File.ReadAllText(defaultTestFile);
                        Console.WriteLine($"Debug mode: Loaded from {defaultTestFile}");
                    }
                    else
                    {
                        Console.WriteLine("Debug mode: Reading from standard input");
                        using (var reader = new StreamReader(Console.OpenStandardInput()))
                        {
                            rawInput = reader.ReadToEnd();
                        }
                    }
                }
#else
                // Normal mode: Read from standard input
                using (var reader = new StreamReader(Console.OpenStandardInput()))
                {
                    rawInput = reader.ReadToEnd();
                }
#endif

                if (string.IsNullOrWhiteSpace(rawInput))
                {
                    Console.WriteLine("Input is empty.");
                    return;
                }

#if DEBUG
                Console.WriteLine("=== Loaded JSON ===");
                Console.WriteLine(rawInput);
                Console.WriteLine("===================");
#endif

                // Parse JSON
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var payload = JsonSerializer.Deserialize<HookPayload>(rawInput, options);

                if (payload == null)
                {
                    Console.WriteLine("Failed to parse JSON.");
                    return;
                }

#if DEBUG
                Console.WriteLine($"HookEventName: '{payload.HookEventName}'");
                Console.WriteLine($"SessionId: '{payload.SessionId}'");
                Console.WriteLine($"Message: '{payload.Message}'");
                Console.WriteLine($"StopHookActive: '{payload.StopHookActive}'");
                Console.WriteLine("===================");
#endif

                string title = "Claude Code";
                string body = rawInput;
                bool requiresAction = false;

                switch (payload.HookEventName)
                {
                    case "Notification":
                        // Get folder name from Cwd
                        string folderName = !string.IsNullOrEmpty(payload.Cwd) ? 
                            Path.GetFileName(payload.Cwd.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)) : string.Empty;
                        body = !string.IsNullOrEmpty(payload.Message) ? payload.Message : "Claude Code is waiting for your action.";
                        if (!string.IsNullOrEmpty(folderName))
                        {
                            body += Environment.NewLine + $" - {folderName}";
                        }
                        requiresAction = true;
                        break;

                    case "Stop":
                        if (payload.StopHookActive != true)
                        {
                            body = "Task execution completed.";
                            requiresAction = true;
                        }
                        else
                        {
                            // No notification if stop hook is already active
                        }
                        break;
                    
                    default:
                        requiresAction = false;
                        break;
                }

                // Show Toast
#if DEBUG
                Console.WriteLine($"Displaying toast notification: {title}");
#endif
                if (requiresAction)
                {
                    new ToastContentBuilder()
                        .SetToastScenario(ToastScenario.Default)
                        .AddText(title)
                        .AddText(body)
                        .Show();
                }
#if DEBUG
                Console.WriteLine("Toast notification sent. Press Enter to exit...");
                Console.ReadLine();
#endif
            }
            catch (Exception ex)
            {
                // Log error to console instead of MessageBox
                Console.Error.WriteLine($"Error processing notification: {ex.Message}");
                Console.Error.WriteLine(ex.StackTrace);
#if DEBUG
                Console.WriteLine("Press Enter to exit...");
                Console.ReadLine();
#endif
            }
        }
    }
    
    public class HookPayload
    {
        [JsonPropertyName("session_id")]
        public string? SessionId { get; set; }
        
        [JsonPropertyName("transcript_path")]
        public string? TranscriptPath { get; set; }
        
        [JsonPropertyName("cwd")]
        public string? Cwd { get; set; }
        
        [JsonPropertyName("permission_mode")]
        public string? PermissionMode { get; set; }
        
        [JsonPropertyName("hook_event_name")]
        public string? HookEventName { get; set; }
        
        [JsonPropertyName("message")]
        public string? Message { get; set; }
        
        [JsonPropertyName("reason")]
        public string? Reason { get; set; }
        
        [JsonPropertyName("stop_hook_active")]
        public bool? StopHookActive { get; set; }
    }
}

