using System.Diagnostics;

namespace OTP.Forms;

public static class ReportDialogs
{
    public static string SelectPath(IWin32Window owner, string filter, string defaultFileName)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = filter,
            FileName = defaultFileName,
            OverwritePrompt = true
        };

        return dialog.ShowDialog(owner) == DialogResult.OK
            ? dialog.FileName
            : throw new OperationCanceledException();
    }

    public static void ShowDone(IWin32Window owner, string path)
    {
        var answer = MessageBox.Show(
            owner,
            $"Отчет сохранен:\n{path}\n\nОткрыть файл?",
            "Отчет сформирован",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Information);

        if (answer == DialogResult.Yes)
        {
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
    }
}
