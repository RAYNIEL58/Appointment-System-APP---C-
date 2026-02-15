using System.Runtime.InteropServices;

namespace EmployeeApp;

internal static class NativeHelper
{
    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;

    [DllImport("user32.dll")]
    private static extern int ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    /// <summary>Moves the form when called from a control on the title bar (e.g. MouseDown).</summary>
    public static void MoveForm(IntPtr formHandle)
    {
        ReleaseCapture();
        SendMessage(formHandle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
    }
}
