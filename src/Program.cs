namespace BusquedasWinForms;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        var formulario = new Form1();
        if (args.Length == 2 && args[0] == "--captura")
            formulario.Shown += async (_, _) => await formulario.CapturarDemostracion(args[1]);
        Application.Run(formulario);
    }    
}
