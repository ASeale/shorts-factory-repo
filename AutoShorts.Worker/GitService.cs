using System.Diagnostics;
using Microsoft.Extensions.Logging;
using System.IO;
using System;

namespace AutoShorts.Worker
{
    public class GitService
    {
        private readonly ILogger<GitService> _logger;

        public GitService(ILogger<GitService> logger)
        {
            _logger = logger;
        }

        public void CommitAsset(string videoPath, string scriptContent, string title, string description)
        {
            var dateSlug = DateTime.Now.ToString("yy-MM-dd");
            var branchName = $"video/{dateSlug}";
            var dir = Path.GetDirectoryName(videoPath) ?? ".";
            var metadataPath = Path.Combine(dir, "metadata.json");
            var scriptPath = Path.Combine(dir, "script.txt");

            // 1. Create Metadata & Script files
            var metadata = $$"""
            {
                "title": "{{title}}",
                "description": "{{description}}",
                "generated_at": "{{DateTime.Now:O}}",
                "tags": ["programming", "shorts", "coding"]
            }
            """;

            File.WriteAllText(metadataPath, metadata);
            File.WriteAllText(scriptPath, scriptContent);

            // 2. Git Operations
            try 
            {
                _logger.LogInformation($"Starting Git workflow for {title}...");

                // Ensure we are on main and up to date
                RunGit("checkout main");
                
                // Create/Switch to feature branch
                // If branch exists, just check it out
                try { RunGit($"checkout -b {branchName}"); } 
                catch { RunGit($"checkout {branchName}"); }

                // Add specific files
                RunGit($"add \"{metadataPath}\" \"{scriptPath}\"");
                
                // Commit
                RunGit($"commit -m \"Auto-generated content: {title}\"");

                // Merge back to main
                RunGit("checkout main");
                RunGit($"merge {branchName}");

                // Optional: Push if remote is configured
                // RunGit("push origin main"); 

                _logger.LogInformation($"Successfully committed asset to branch {branchName} and merged to main.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to execute Git workflow.");
                // Attempt recovery: checkout main to ensure clean slate for next run
                try { RunGit("checkout main"); } catch { }
                throw;
            }
        }

        private void RunGit(string arguments)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "git",
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                // Ensure we run git from the repo root (assumed to be project root or parent)
                WorkingDirectory = Directory.GetCurrentDirectory() 
            };

            using var process = Process.Start(startInfo);
            if (process == null) throw new InvalidOperationException("Failed to start git process.");

            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                var error = process.StandardError.ReadToEnd();
                // Filter out common non-fatal warnings if needed, but for now throw on error
                // "already exists" for branch creation is handled in the try/catch block above
                throw new Exception($"Git command 'git {arguments}' failed (Exit Code {process.ExitCode}): {error}");
            }
        }
    }
}