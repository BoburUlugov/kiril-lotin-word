using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Kiril → Lotin o'rnatuvchisi")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

// Kiril → Lotin Word nadstroykasi o'rnatuvchisi.
//   KirilLotin-Setup.exe             - o'rnatish
//   KirilLotin-Setup.exe /uninstall  - o'chirish
//   /silent                          - dialog oynalarsiz (xato kodi: 0 = OK, 1 = xato, 2 = Word ochiq)
static class Setup
{
    const string AppName = "Kiril → Lotin (Word nadstroyka)";
    const string ProgId = "KirilLotin.Connect";
    const string DllName = "KirilLotin.dll";
    const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\KirilLotin";

    static bool silent;

    [STAThread]
    static int Main(string[] args)
    {
        bool uninstall = false;
        foreach (string a in args)
        {
            string x = a.ToLowerInvariant();
            if (x == "/uninstall" || x == "-uninstall") uninstall = true;
            if (x == "/silent" || x == "-silent" || x == "/s") silent = true;
        }

        try
        {
            if (!WaitForWordClosed()) return 2;
            if (uninstall) DoUninstall(); else DoInstall();
            return 0;
        }
        catch (Exception ex)
        {
            Show("Xatolik: " + ex.Message, MessageBoxIcon.Error);
            return 1;
        }
    }

    static string InstallDir
    {
        get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "KirilLotin"); }
    }

    // ---------------- o'rnatish ----------------

    static void DoInstall()
    {
        string dir = InstallDir;
        Directory.CreateDirectory(dir);
        string dll = Path.Combine(dir, DllName);

        // 1) DLL ni o'rnatuvchi ichidan chiqarib olamiz
        using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(DllName))
        using (FileStream f = new FileStream(dll, FileMode.Create, FileAccess.Write))
        {
            if (s == null) throw new InvalidOperationException("O'rnatuvchi buzilgan (DLL topilmadi).");
            s.CopyTo(f);
        }

        // 2) O'rnatuvchining o'zini ham nusxalaymiz (o'chirish uchun)
        string self = Assembly.GetExecutingAssembly().Location;
        string setupCopy = Path.Combine(dir, "KirilLotin-Setup.exe");
        if (!string.Equals(Path.GetFullPath(self), Path.GetFullPath(setupCopy), StringComparison.OrdinalIgnoreCase))
            File.Copy(self, setupCopy, true);

        // 3) COM sinfini ro'yxatdan o'tkazamiz (64-bit ko'rinish - hozirgi jarayon)
        RegisterCom(dll);
        // 32-bitli Office uchun 32-bit ko'rinish
        string regasm32 = Path.Combine(Environment.GetEnvironmentVariable("WINDIR"), @"Microsoft.NET\Framework\v4.0.30319\RegAsm.exe");
        if (Environment.Is64BitOperatingSystem && File.Exists(regasm32)) RunTool(regasm32, "/silent /codebase \"" + dll + "\"");

        // 4) Word'ga yuklanish yozuvi (har ikkala ko'rinishda, barcha foydalanuvchilar uchun)
        foreach (RegistryView view in Views())
        {
            using (RegistryKey hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
            using (RegistryKey k = hklm.CreateSubKey(@"Software\Microsoft\Office\Word\Addins\" + ProgId))
            {
                k.SetValue("FriendlyName", "Kiril → Lotin");
                k.SetValue("Description", "Kirill va lotin matnni yangi o'zbek lotin alifbosiga (ö ğ ş ç) va kirillga o'giradi");
                k.SetValue("LoadBehavior", 3, RegistryValueKind.DWord);
            }
        }

        // 5) "Dasturlar va imkoniyatlar" ro'yxati
        using (RegistryKey hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
        using (RegistryKey k = hklm.CreateSubKey(UninstallKey))
        {
            k.SetValue("DisplayName", AppName);
            k.SetValue("DisplayVersion", "1.0.0");
            k.SetValue("Publisher", "Kiril → Lotin");
            k.SetValue("InstallLocation", dir);
            k.SetValue("DisplayIcon", setupCopy);
            k.SetValue("UninstallString", "\"" + setupCopy + "\" /uninstall");
            k.SetValue("QuietUninstallString", "\"" + setupCopy + "\" /uninstall /silent");
            k.SetValue("NoModify", 1, RegistryValueKind.DWord);
            k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
        }

        Show("O'rnatildi.\n\nWord'ni oching: lentada \"Kiril → Lotin\" yorlig'i paydo bo'ladi.", MessageBoxIcon.Information);
    }

    static void RegisterCom(string dll)
    {
        Assembly asm = Assembly.LoadFrom(dll);
        RegistrationServices rs = new RegistrationServices();
        if (!rs.RegisterAssembly(asm, AssemblyRegistrationFlags.SetCodeBase))
            throw new InvalidOperationException("COM sinfi ro'yxatdan o'tmadi.");
    }

    // ---------------- o'chirish ----------------

    static void DoUninstall()
    {
        string dir = InstallDir;
        string dll = Path.Combine(dir, DllName);

        if (File.Exists(dll))
        {
            try
            {
                Assembly asm = Assembly.LoadFrom(dll);
                new RegistrationServices().UnregisterAssembly(asm);
            }
            catch { }
            string regasm32 = Path.Combine(Environment.GetEnvironmentVariable("WINDIR"), @"Microsoft.NET\Framework\v4.0.30319\RegAsm.exe");
            if (Environment.Is64BitOperatingSystem && File.Exists(regasm32)) RunTool(regasm32, "/silent /unregister \"" + dll + "\"");
        }

        foreach (RegistryView view in Views())
        {
            using (RegistryKey hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                hklm.DeleteSubKeyTree(@"Software\Microsoft\Office\Word\Addins\" + ProgId, false);
        }
        using (RegistryKey hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
            hklm.DeleteSubKeyTree(UninstallKey, false);
        try
        {
            using (RegistryKey hkcu = Registry.CurrentUser)
                hkcu.DeleteSubKeyTree(@"Software\Microsoft\Office\Word\Addins\" + ProgId, false);
        }
        catch { }

        // Fayllarni o'chiramiz. DLL va o'rnatuvchining o'zi hozir band bo'lgani uchun, jarayon tugagach o'chiriladi.
        ScheduleSelfDelete(dir);

        Show("O'chirildi.", MessageBoxIcon.Information);
    }

    static void ScheduleSelfDelete(string dir)
    {
        try
        {
            string self = Assembly.GetExecutingAssembly().Location;
            if (self.StartsWith(dir, StringComparison.OrdinalIgnoreCase))
            {
                // cmd /c ping ... & del & rmdir  - jarayon tugagach o'chiradi
                string dllPath = Path.Combine(dir, DllName);
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe",
                    "/c ping 127.0.0.1 -n 3 >nul & del /f /q \"" + self + "\" \"" + dllPath + "\" & rmdir \"" + dir + "\"");
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                Process.Start(psi);
            }
            else
            {
                // O'rnatuvchi boshqa joydan ishga tushirilgan: DLL band bo'lgani uchun cmd orqali o'chiramiz
                string s2 = Path.Combine(dir, "KirilLotin-Setup.exe");
                ProcessStartInfo psi2 = new ProcessStartInfo("cmd.exe",
                    "/c ping 127.0.0.1 -n 3 >nul & del /f /q \"" + s2 + "\" \"" + Path.Combine(dir, DllName) + "\" & rmdir \"" + dir + "\"");
                psi2.CreateNoWindow = true;
                psi2.UseShellExecute = false;
                Process.Start(psi2);
            }
        }
        catch { }
    }

    // ---------------- yordamchi ----------------

    static RegistryView[] Views()
    {
        return Environment.Is64BitOperatingSystem
            ? new RegistryView[] { RegistryView.Registry64, RegistryView.Registry32 }
            : new RegistryView[] { RegistryView.Default };
    }

    static void RunTool(string exe, string args)
    {
        ProcessStartInfo psi = new ProcessStartInfo(exe, args);
        psi.CreateNoWindow = true;
        psi.UseShellExecute = false;
        using (Process p = Process.Start(psi))
        {
            p.WaitForExit();
            if (p.ExitCode != 0) throw new InvalidOperationException("RegAsm xatosi (kod " + p.ExitCode + ").");
        }
    }

    static bool WaitForWordClosed()
    {
        while (Process.GetProcessesByName("WINWORD").Length > 0)
        {
            if (silent) { return false; }
            DialogResult r = MessageBox.Show("Microsoft Word ochiq.\nHujjatlaringizni saqlab, Word'ni yoping, so'ng OK ni bosing.",
                AppName, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (r != DialogResult.OK) return false;
        }
        return true;
    }

    static void Show(string text, MessageBoxIcon icon)
    {
        if (silent) return;
        MessageBox.Show(text, AppName, MessageBoxButtons.OK, icon);
    }
}
