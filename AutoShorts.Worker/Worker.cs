using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Diagnostics;
using System.IO;

namespace AutoShorts.Worker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly VideoAssembler _assembler;
        private readonly GitService _gitService;

        public Worker(ILogger<Worker> logger, VideoAssembler assembler, GitService gitService)
        {
            _logger = logger;
            _assembler = assembler;
            _gitService = gitService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);

            // Load Environment Variables
            EnvConfig.LoadEnv();

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // 1. Research (Node.js)
                    _logger.LogInformation("Starting research...");
                    RunNodeResearch();

                    // 2. Parse Results
                    var trends = LoadTrends();
                    if (trends.Count > 0)
                    {
                        var trend = trends[0]; // Process top trend
                        _logger.LogInformation($"Processing trend: {trend.Title}");

                        // 3. Scripting (Mock LLM Call)
                        var script = GenerateScript(trend);
                        
                        // 4. Voiceover (Mock ElevenLabs Call)
                        var audioPath = GenerateAudio(script);

                        // 5. Assembly (FFmpeg)
                        // Mock paths for demo
                        var bgPath = "assets/bg.jpg"; 
                        var overlayPath = "assets/overlay.png";
                        var subsPath = "assets/subs.srt";
                        var outputPath = Path.Combine(EnvConfig.OutputPath, $"short_{DateTime.Now:yyyyMMddHHmmss}.mp4");
                        
                        // _assembler.AssembleVideo(bgPath, overlayPath, subsPath, audioPath, outputPath);
                        
                        _logger.LogInformation($"Video would be generated at: {outputPath}");

                        // 6. Autonomous Git Commit
                        _gitService.CommitAsset(outputPath, script, trend.Title, trend.Summary);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during processing loop.");
                }

                await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
            }
        }

        private void RunNodeResearch()
        {
            var psi = new ProcessStartInfo("node", "researcher.js")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).FullName // Assuming running from bin/Debug...
            };
            // In a real deployment, paths need careful management.
        }

        private List<Trend> LoadTrends()
        {
            // Mock data loading
            return new List<Trend> { new Trend { Title = "Mock Trend", Summary = "Mock Summary", Url = "http://mock" } };
        }

        private string GenerateScript(Trend trend) => "Mock Script Content";
        private string GenerateAudio(string script) => "assets/mock_audio.mp3";

        class Trend { public string Title { get; set; } public string Summary { get; set; } public string Url { get; set; } }
    }
}