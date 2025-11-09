using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace XrayProcessor.Controllers
{
    public class PythonTestController : Controller
    {
        public IActionResult TorchCheck(string filePath = "")
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = @"C:\venv\Scripts\python.exe",
                    Arguments = @"C:\git\X-RayImageProcessor\python\analyze_xray.py",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = @"C:\git\X-RayImageProcessor"
                };

                // 🔧 Explicitly set environment for Python virtual env
               
                psi.EnvironmentVariables["PATH"] = @"C:\venv\Scripts;" + Environment.GetEnvironmentVariable("PATH");
                psi.EnvironmentVariables["VIRTUAL_ENV"] = @"C:\venv";


                using var process = Process.Start(psi);
                if (process == null)
                    return Content("❌ Could not start Python process");

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (!string.IsNullOrWhiteSpace(error))
                    return Content($"⚠️ Python error:\n{error}");

                return Content($"✅ Output:\n{output}");
            }
            catch (Exception ex)
            {
                return Content($"💥 Exception: {ex.Message}");
            }
        }
    }
}
