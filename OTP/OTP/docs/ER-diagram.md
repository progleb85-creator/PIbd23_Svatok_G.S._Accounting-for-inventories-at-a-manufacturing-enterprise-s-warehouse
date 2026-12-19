# ER-диаграмма (вариант 14)

```mermaid
erDiagram
    MATERIAL {
        int Id PK
        string Name
        enum Unit
        flags Properties
        decimal MinStock
    }
    PRODUCT {
        int Id PK
        string Article
        string Name
    }
    WAREHOUSE {
        int Id PK
        string Name
        string Address
    }
    PRODUCT_MATERIAL {
        int ProductId FK
        int MaterialId FK
        decimal QuantityPerUnit
    }
    STOCK_MOVEMENT {
        int Id PK
        date Date
        enum Type
        int WarehouseId FK
    }
    MOVEMENT_ITEM {
        int StockMovementId FK
        int MaterialId FK
        decimal Quantity
    }
    PURCHASE_REQUEST {
        int Id PK
        date Date
        int MaterialId FK
        decimal Quantity
        enum Status
    }

    PRODUCT ||--o{ PRODUCT_MATERIAL : "состав"
    MATERIAL ||--o{ PRODUCT_MATERIAL : "норма расхода"
    WAREHOUSE ||--o{ STOCK_MOVEMENT : "хранит"
    STOCK_MOVEMENT ||--|{ MOVEMENT_ITEM : "содержит"
    MATERIAL ||--o{ MOVEMENT_ITEM : "движется"
    MATERIAL ||--o{ PURCHASE_REQUEST : "закупается"
```
