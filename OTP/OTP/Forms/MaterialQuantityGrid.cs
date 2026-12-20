namespace OTP.Forms;

public sealed class MaterialQuantityGrid : DataGridView
{
    private const int MaterialColumn = 0;
    private const int QuantityColumn = 1;

    public MaterialQuantityGrid(IReadOnlyList<Material> materials, string quantityHeader)
    {
        AllowUserToAddRows = true;
        AllowUserToDeleteRows = true;
        RowHeadersVisible = false;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        BackgroundColor = SystemColors.Window;

        Columns.Add(new DataGridViewComboBoxColumn
        {
            HeaderText = "Материал",
            DataSource = materials,
            DisplayMember = nameof(Material.Name),
            ValueMember = nameof(Material.Id),
            FlatStyle = FlatStyle.Flat
        });
        Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = quantityHeader,
            ValueType = typeof(decimal)
        });

        DataError += OnDataError;
    }

    public IReadOnlyList<(int MaterialId, decimal Quantity)> ReadRows()
    {
        EndEdit();
        var result = new List<(int MaterialId, decimal Quantity)>();

        foreach (DataGridViewRow row in Rows)
        {
            if (row.IsNewRow)
            {
                continue;
            }

            if (row.Cells[MaterialColumn].Value is not int materialId)
            {
                throw new ArgumentException($"Выберите материал в строке {row.Index + 1}.");
            }

            if (row.Cells[QuantityColumn].Value is not decimal quantity)
            {
                throw new ArgumentException($"Укажите количество в строке {row.Index + 1}.");
            }

            if (result.Any(r => r.MaterialId == materialId))
            {
                throw new ArgumentException($"Материал в строке {row.Index + 1} указан повторно.");
            }

            result.Add((materialId, quantity));
        }

        return result;
    }

    public void LoadRows(IEnumerable<(int MaterialId, decimal Quantity)> rows)
    {
        foreach (var (materialId, quantity) in rows)
        {
            Rows.Add(materialId, quantity);
        }
    }

    private void OnDataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        e.ThrowException = false;

        if (e.ColumnIndex == QuantityColumn)
        {
            MessageBox.Show(this, "Введите корректное числовое значение.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
