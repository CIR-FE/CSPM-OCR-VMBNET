using Microsoft.Extensions.Logging;

namespace HandeyeCalibration.App.Controls;

public partial class Logger : UserControl
{
    public Logger()
    {
        InitializeComponent();
    }

    public void AddLog(string message, LogLevel logLevel = LogLevel.Information)
    {
        if (InvokeRequired)
        {
            Invoke(new Action(() => AddLog(message, logLevel)));
        }

        Color color = logLevel switch
        {
            LogLevel.Error => Color.Red,
            LogLevel.Warning => Color.Yellow,
            _ => Color.Black,
        };

        richTextBox1.SelectionStart = richTextBox1.TextLength;
        richTextBox1.SelectionLength = 0;
        richTextBox1.SelectionColor = color;
        richTextBox1.AppendText(message + Environment.NewLine);
        richTextBox1.ScrollToCaret();
    }
}
