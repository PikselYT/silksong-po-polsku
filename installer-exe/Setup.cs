// Instalator w jednym pliku: rozpakowuje dołączoną paczkę do folderu tymczasowego
// i uruchamia z niej install.ps1, czyli tę samą logikę co Zainstaluj.bat.
// Kompilowany kompilatorem z .NET Framework (jest w każdym Windowsie), więc składnia C# 5.
using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;

static class Setup
{
    static int Main(string[] args)
    {
        Console.Title = "Spolszczenie Silksonga";
        string dir = Path.Combine(Path.GetTempPath(), "SilksongPL-setup-" + Guid.NewGuid().ToString("N").Substring(0, 8));
        try
        {
            Directory.CreateDirectory(dir);
            using (Stream payload = Assembly.GetExecutingAssembly().GetManifestResourceStream("paczka.zip"))
            using (ZipArchive zip = new ZipArchive(payload, ZipArchiveMode.Read))
                zip.ExtractToDirectory(dir);

            StringBuilder line = new StringBuilder("-NoProfile -ExecutionPolicy Bypass -File \"" + Path.Combine(dir, "install.ps1") + "\"");
            foreach (string a in args) line.Append(" \"" + a.TrimEnd('\\').Replace("\"", "") + "\"");
            ProcessStartInfo start = new ProcessStartInfo("powershell.exe", line.ToString());
            start.UseShellExecute = false;
            using (Process p = Process.Start(start))
            {
                p.WaitForExit();
                return p.ExitCode;
            }
        }
        catch (Exception e)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("[BŁĄD] Instalator nie mógł się uruchomić: " + e.Message);
            Console.WriteLine("Pobierz paczkę ZIP ze strony projektu i uruchom Zainstaluj.bat.");
            Console.ReadLine();
            return 1;
        }
        finally
        {
            try { Directory.Delete(dir, true); } catch { }
        }
    }
}
