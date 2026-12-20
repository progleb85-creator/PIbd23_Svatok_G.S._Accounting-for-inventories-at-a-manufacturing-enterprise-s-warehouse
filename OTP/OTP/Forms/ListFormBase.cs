using Microsoft.EntityFrameworkCore;

namespace OTP.Forms;

public abstract class ListFormBase<T> : Form where T : class
{
    private readonly DataGridView _grid = new();
    private List<T> _items = new();

    protected ListFormBase(string title, string[] headers, bool editable)
    {
        Text = title;
        ClientSize = new Size(860, 460);
        StartPosition = FormStartPosition.CenterParent;

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.MultiSelect = false;
        _grid.RowHeadersVisible = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = SystemColors.Window;

        foreach (var header in headers)
        {
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = header,
                HeaderText = header,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(6) };
        buttons.Controls.Add(CreateButton("Добавить", (_, _) => OnAdd()));

        if (editable)
        {
            buttons.Controls.Add(CreateButton("Изменить", (_, _) => OnEdit()));
            buttons.Controls.Add(CreateButton("Удалить", (_, _) => OnRemove()));
        }

        Controls.Add(_grid);
        Controls.Add(buttons);
        Load += (_, _) => Reload();
    }

    protected abstract IReadOnlyList<T> GetItems();

    protected abstract object[] ToRow(T item);

    protected abstract bool Create();

    protected virtual bool Edit(T item) => false;

    protected virtual bool Remove(T item) => false;

    private static Button CreateButton(string text, EventHandler handler)
    {
        var button = new Button { Text = text, Width = 110, Height = 28 };
        button.Click += handler;
        return button;
    }

    private T? GetSelected()
    {
        if (_grid.CurrentRow is { } row && row.Index < _items.Count)
        {
            return _items[row.Index];
        }

        MessageBox.Show(this, "Выберите запись в списке.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        return null;
    }

    private void Reload()
    {
        _items = GetItems().ToList();
        _grid.Rows.Clear();

        foreach (var item in _items)
        {
            _grid.Rows.Add(ToRow(item));
        }
    }

    private void OnAdd()
    {
        if (Create())
        {
            Reload();
        }
    }

    private void OnEdit()
    {
        if (GetSelected() is { } item && Edit(item))
        {
            Reload();
        }
    }

    private void OnRemove()
    {
        if (GetSelected() is not { } item)
        {
            return;
        }

        var answer = MessageBox.Show(this, "Удалить выбранную запись?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (answer != DialogResult.Yes)
        {
            return;
        }

        try
        {
            if (Remove(item))
            {
                Reload();
            }
        }
        catch (DbUpdateException)
        {
            MessageBox.Show(this, "Запись нельзя удалить: она используется в других данных.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
