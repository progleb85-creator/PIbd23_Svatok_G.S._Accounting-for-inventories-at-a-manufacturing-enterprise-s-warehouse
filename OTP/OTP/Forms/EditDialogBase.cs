namespace OTP.Forms;

public abstract class EditDialogBase : Form
{
    private readonly TableLayoutPanel _fields = new();
    private readonly bool _closeOnSuccess;

    protected EditDialogBase(string title, int height, int width = 440, string saveText = "Сохранить", bool closeOnSuccess = true)
    {
        _closeOnSuccess = closeOnSuccess;
        Text = title;
        ClientSize = new Size(width, height);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        _fields.Dock = DockStyle.Fill;
        _fields.Padding = new Padding(10);
        _fields.ColumnCount = 2;
        _fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        _fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var cancelButton = new Button { Text = closeOnSuccess ? "Отмена" : "Закрыть", Width = 100, Height = 28, DialogResult = DialogResult.Cancel };
        var saveButton = new Button { Text = saveText, Width = 130, Height = 28 };
        saveButton.Click += (_, _) => OnSave();

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 44,
            Padding = new Padding(8),
            FlowDirection = FlowDirection.RightToLeft
        };
        buttons.Controls.Add(cancelButton);
        buttons.Controls.Add(saveButton);

        CancelButton = cancelButton;
        Controls.Add(_fields);
        Controls.Add(buttons);
    }

    protected abstract void Apply();

    protected void AddRow(string label, Control control, int height = 28, bool stretch = false)
    {
        var row = _fields.RowStyles.Count;
        _fields.RowStyles.Add(stretch ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, height + 6));
        _fields.RowCount = row + 1;

        control.Dock = DockStyle.Fill;
        _fields.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        _fields.Controls.Add(control, 1, row);
    }

    private void OnSave()
    {
        try
        {
            Apply();

            if (_closeOnSuccess)
            {
                DialogResult = DialogResult.OK;
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Serilog.Log.Error(ex, "Ошибка доступа к файлу при сохранении");
            MessageBox.Show(
                this,
                "Не удалось записать файл. Возможно, он открыт в другой программе или нет прав на запись.\n\n" + ex.Message,
                "Ошибка сохранения",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
