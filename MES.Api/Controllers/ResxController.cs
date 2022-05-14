using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.IO;

namespace MES.Api.Controllers
{
    public class ResxController : Controller
    {
        private readonly IWebHostEnvironment _environment;

        public ResxController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public IActionResult Index()
        {
            Process cmd = new Process();
            cmd.StartInfo.FileName = "cmd.exe";
            cmd.StartInfo.RedirectStandardInput = true;
            cmd.StartInfo.RedirectStandardOutput = true;
            cmd.StartInfo.WorkingDirectory = Directory.GetCurrentDirectory();
            //cmd.StartInfo.CreateNoWindow = false;
            //cmd.StartInfo.UseShellExecute = false;
            cmd.Start();

            var targetResource = _environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Mvc\\Resources\\Models";
            //cmd.StandardInput.WriteLine($@"rmdir /Q /S \.\Resources");
            var currentDir = System.IO.Directory.GetCurrentDirectory();
            cmd.StandardInput.WriteLine($@"copy /Y ..\{targetResource}\*.resx ..\Hanyco\Resources\Models\");
            cmd.StandardInput.WriteLine($@"dotnet build ..\Hanyco");
            cmd.StandardInput.WriteLine($@"copy /Y ..\Hanyco\bin\Debug\net5.0\fa\*.* ..\fa");
            cmd.StandardInput.WriteLine($@"copy /Y ..\Hanyco\bin\Debug\net5.0\en\*.* ..\en");

            //cmd.StandardInput.WriteLine($@"");

            cmd.StandardInput.Flush();
            cmd.StandardInput.Close();
            cmd.WaitForExit();


            return Ok();
        }
    }
}
