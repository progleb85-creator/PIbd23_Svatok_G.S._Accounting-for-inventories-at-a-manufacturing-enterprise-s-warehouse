using System.ComponentModel.DataAnnotations.Schema;
using OTP.Entities.Enums;

namespace OTP.Entities;

public sealed class StockMovement : Entity
{
    private readonly List<MovementItem> _items = new();

    private StockMovement()
    {
    }

    [Column(TypeName = "date")]
    public DateTime Date { get; private set; }

    public MovementType Type { get; private set; }

    public int WarehouseId { get; private set; }

    [ForeignKey(nameof(WarehouseId))]
    public Warehouse? Warehouse { get; private set; }

    public IReadOnlyList<MovementItem> Items => _items;

    public static StockMovement Create(DateTime date, MovementType type, int warehouseId, IEnumerable<MovementItem> items)
    {
        var validItems = Guard.NotNull(items, nameof(items)).ToList();

        if (validItems.Count == 0)
        {
            throw new ArgumentException("Добавьте в документ хотя бы один материал.");
        }

        var movement = new StockMovement
        {
            Date = date,
            Type = type,
            WarehouseId = Guard.Selected(warehouseId, "Склад")
        };
        movement._items.AddRange(validItems);
        return movement;
    }
}
