using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Diagnostics;

namespace XRayImageProcessor.Pages
{
    public class AnalyzeXrayModel : PageModel
    {
        [BindProperty]
        public IFormFile UploadedImage { get; set; }

        public string ResultMessage { get; set; }

        // ✅ Toggle this to true to see full debug output from Python
        private readonly bool DebugMode = true;

        public async Task<IActionResult> OnPostAsync()
        {
            if (UploadedImage == null)
            {
                ResultMessage = "Please upload an image.";
                return Page();
            }

            // ✅ Save uploaded image to a temporary file
            var filePath = Path.GetTempFileName();
            using (var stream = System.IO.File.Create(filePath))
            {
                await UploadedImage.CopyToAsync(stream);
            }

            // --- STEP 1: Define paths ---
            string pythonExe = @"C:\venv\Scripts\python.exe";
            string scriptPath = @"C:\git\X-RayImageProcessor\python\analyze_xray.py";
            string imagePath = filePath; // Change if testing uploads

            // --- STEP 2: Build process info ---
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = pythonExe,
                Arguments = $"\"{scriptPath}\" \"{imagePath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = @"C:\git\X-RayImageProcessor"
            };

            // --- STEP 3: Explicitly load venv environment ---
           
            psi.EnvironmentVariables["PATH"] = @"C:\venv\Scripts;" + System.Environment.GetEnvironmentVariable("PATH");
            psi.EnvironmentVariables["VIRTUAL_ENV"] = @"C:\venv";


            // ✅ Launch process
            using var process = Process.Start(psi);
            if (process == null)
            {
                ResultMessage = "❌ Could not start Python process.";
                return Page();
            }

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            // ✅ DEBUG MODE: show everything
            if (DebugMode)
            {
                ResultMessage = $"🧠 DEBUG MODE ENABLED 🧠\n\n" +
                                $"📤 Python Output:\n{output}\n\n" +
                                $"⚠️ Python Error:\n{error}\n\n" +
                                $"💻 Working Directory: {psi.WorkingDirectory}\n" +
                                $"🐍 Python Executable: {psi.FileName}";
                return Page();
            }

            // ✅ Normal mode: show parsed predictions
            if (!string.IsNullOrWhiteSpace(error))
            {
                ResultMessage = $"Error: {error}";
            }
            else
            {
                try
                {
                    var predictions = JsonConvert.DeserializeObject<Dictionary<string, float>>(output);
                    ResultMessage = "Top Findings: " +
                                    string.Join(", ", predictions.Select(kv => $"{kv.Key} ({kv.Value:P1})"));
                }
                catch
                {
                    ResultMessage = "Unexpected output: " + output;
                }
            }

            return Page();
        }
    }
}
