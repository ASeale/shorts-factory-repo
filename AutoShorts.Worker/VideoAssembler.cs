using System.Diagnostics;
using System.IO;

namespace AutoShorts.Worker
{
    public class VideoAssembler
    {
        private const string FFMPEG_PATH = "ffmpeg"; // Ensure ffmpeg is in PATH

        public void AssembleVideo(string backgroundImage, string overlayContent, string subtitlesFile, string audioFile, string outputFilename)
        {
            var filterComplex = 
                $"[0:v]scale=1080:1920:force_original_aspect_ratio=increase,crop=1080:1920,boxblur=20:5[bg];" + 
                $"[1:v]scale=900:-1[ov];" + 
                $"[bg][ov]overlay=(W-w)/2:(H-h)/2[base];" +
                $"[base]subtitles={subtitlesFile}:force_style='FontName=Arial,FontSize=24,PrimaryColour=&H00FFFF,OutlineColour=&H000000,BorderStyle=3'[v]";

            var args = $"-y -i \"{backgroundImage}\" -i \"{overlayContent}\" -i \"{audioFile}\" " +
                       $"-filter_complex \"{filterComplex}\" -map \"[v]\" -map 2:a " +
                       $"-c:v libx264 -preset fast -crf 23 -c:a aac -b:a 192k -movflags +faststart \"{outputFilename}\"";

            RunProcess(FFMPEG_PATH, args);
        }

        private void RunProcess(string filename, string arguments)
        {
            var psi = new ProcessStartInfo(filename, arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            if (process == null) throw new InvalidOperationException("Failed to start FFmpeg process.");
            
            process.WaitForExit();
            if (process.ExitCode != 0)
            {
                var error = process.StandardError.ReadToEnd();
                throw new Exception($"FFmpeg failed with exit code {process.ExitCode}: {error}");
            }
        }
    }
}