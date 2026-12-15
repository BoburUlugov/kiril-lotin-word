using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

[assembly: AssemblyTitle("Kiril → Lotin (Word nadstroyka)")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: ComVisible(false)]

namespace KirilLotin
{
    // --- Office interfeyslari (PIA/Visual Studio kerak bo'lmasligi uchun o'zimiz e'lon qilamiz) ---

    [ComImport, Guid("B65AD801-ABAF-11D0-BB8B-00A0C90F2744"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
    public interface IDTExtensibility2
    {
        void OnConnection([In, MarshalAs(UnmanagedType.IDispatch)] object Application, [In] int ConnectMode,
                          [In, MarshalAs(UnmanagedType.IDispatch)] object AddInInst, [In, MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)] ref Array custom);
        void OnDisconnection([In] int RemoveMode, [In, MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)] ref Array custom);
        void OnAddInsUpdate([In, MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)] ref Array custom);
        void OnStartupComplete([In, MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)] ref Array custom);
        void OnBeginShutdown([In, MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_VARIANT)] ref Array custom);
    }

    [ComImport, Guid("000C0396-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
    public interface IRibbonExtensibility
    {
        [return: MarshalAs(UnmanagedType.BStr)]
        string GetCustomUI([In, MarshalAs(UnmanagedType.BStr)] string RibbonID);
    }

    [ComVisible(true)]
    [Guid("6B1F3C52-8D4E-4A7B-9C21-5E0F7A3D2B91")]
    [ProgId("KirilLotin.Connect")]
    [ClassInterface(ClassInterfaceType.AutoDispatch)]
    public class Connect : IDTExtensibility2, IRibbonExtensibility
    {
        private dynamic _app;

        // ---------------- IDTExtensibility2 ----------------

        // Nosozliklarni topish uchun: %TEMP%\KirilLotin.log
        internal static void Log(string msg)
        {
            try { File.AppendAllText(Path.Combine(Path.GetTempPath(), "KirilLotin.log"), DateTime.Now.ToString("HH:mm:ss ") + msg + "\r\n"); }
            catch { }
        }

        public void OnConnection(object application, int connectMode, object addInInst, ref Array custom)
        {
            Log("OnConnection, mode=" + connectMode);
            _app = application;
            try
            {
                // Sinash uchun: ComAddIn.Object orqali metodlarni chaqirish mumkin
                ((dynamic)addInInst).Object = this;
            }
            catch (Exception ex) { Log("addInInst.Object xato: " + ex.Message); }
        }

        public void OnDisconnection(int removeMode, ref Array custom) { _app = null; }
        public void OnAddInsUpdate(ref Array custom) { }
        public void OnStartupComplete(ref Array custom) { }
        public void OnBeginShutdown(ref Array custom) { }

        // ---------------- IRibbonExtensibility ----------------

        public string GetCustomUI(string ribbonID)
        {
            try
            {
                Log("GetCustomUI " + ribbonID);
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream st = asm.GetManifestResourceStream("KirilLotin.Ribbon.xml"))
                using (StreamReader rd = new StreamReader(st, System.Text.Encoding.UTF8))
                {
                    return rd.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                Log("GetCustomUI xato: " + ex);
                throw;
            }
        }

        // ---------------- Lenta tugmalari (onAction) ----------------

        // Ikki tugma. Matn belgilangan bo'lsa - faqat belgilangan joy, aks holda - butun hujjat.
        public void OnToNewLatin(object control) { Run(false, Mode.ToNewLatin); }
        public void OnToCyrillic(object control) { Run(false, Mode.ToCyrillic); }

        // Sinov uchun ochiq metodlar (dialog oynalarsiz, xatoni chaqiruvchiga qaytaradi)
        public int ToNewLatin() { return Run(true, Mode.ToNewLatin); }
        public int ToCyrillic() { return Run(true, Mode.ToCyrillic); }

        private int Run(bool silent, Mode mode)
        {
            try
            {
                if (_app == null) return 0;
                if (_app.Documents.Count == 0)
                {
                    if (!silent) Info("Hujjat ochilmagan.");
                    return 0;
                }
                bool hasSelection = _app.Selection.Start != _app.Selection.End;
                int n = hasSelection
                    ? WordOps.ConvertSelection(_app, mode)
                    : WordOps.ConvertDocument(_app, _app.ActiveDocument, mode);

                string name = mode == Mode.ToNewLatin ? "Yangi lotinga" : "Kirillga";
                try { _app.StatusBar = name + (hasSelection ? " (belgilangan matn): " : " (butun hujjat): ") + n + " ta so'z o'zgartirildi."; } catch { }
                return n;
            }
            catch (Exception ex)
            {
                Log("Run xato: " + ex);
                if (silent) throw;
                MessageBox.Show("Xatolik: " + ex.Message, "Kiril → Lotin", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private static void Info(string text)
        {
            MessageBox.Show(text, "Kiril → Lotin", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
