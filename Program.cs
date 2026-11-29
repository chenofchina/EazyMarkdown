using System;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using WinRT;

namespace EazyMarkdown;

public static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        Localization.Initialize(args);
        TrySetWindowsAppRuntimeBaseDirectory();

        ComWrappersSupport.InitializeComWrappers();
        Application.Start(_ =>
        {
            var context = new DispatcherQueueSynchronizationContext(
                DispatcherQueue.GetForCurrentThread());
            SynchronizationContext.SetSynchronizationContext(context);
            new App();
        });
    }

    private static void TrySetWindowsAppRuntimeBaseDirectory()
    {
        // For single-file publishing, native Windows App SDK binaries are extracted to a
        // temporary directory. The SDK auto-initializer points
        // MICROSOFT_WINDOWSAPPRUNTIME_BASE_DIRECTORY at AppContext.BaseDirectory, which is
        // the EXE directory for a single-file app. Point it at the actual extraction
        // directory so undocked RegFree WinRT can locate Microsoft.UI.Xaml.dll and friends.
        try
        {
            if (AppContext.GetData("NATIVE_DLL_SEARCH_DIRECTORIES") is not string directories)
            {
                return;
            }

            foreach (var directory in directories.Split(
                         Path.PathSeparator,
                         StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (File.Exists(Path.Combine(directory, "Microsoft.WindowsAppRuntime.dll")))
                {
                    Environment.SetEnvironmentVariable(
                        "MICROSOFT_WINDOWSAPPRUNTIME_BASE_DIRECTORY",
                        directory);
                    return;
                }
            }
        }
        catch
        {
            // Normal folder-based deployments already have the correct base directory.
        }
    }
}