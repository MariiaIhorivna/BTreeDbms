using BTreeDbms;

Thread uiThread = new Thread(RunApplication);
uiThread.SetApartmentState(ApartmentState.STA);
uiThread.Start();
uiThread.Join(); 

// Налаштування WinForms і запуск головної форми.
static void RunApplication()
{
    Application.SetHighDpiMode(HighDpiMode.SystemAware);
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);
    Application.Run(new MainForm());
}
