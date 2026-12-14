-- T-SQL reporting examples for InventoryOrderDb

-- 1. Sales by product
SELECT  p.Sku, p.Name,
        SUM(oi.Quantity)                AS UnitsSold,
        SUM(oi.Quantity * oi.UnitPrice) AS Revenue
FROM    OrderItems oi
JOIN    Products   p ON p.Id = oi.ProductId
GROUP BY p.Sku, p.Name
ORDER BY Revenue DESC;

-- 2. Low-stock report
SELECT Sku, Name, StockQuantity
FROM   Products
WHERE  StockQuantity <= 10
ORDER BY StockQuantity;

-- 3. Stored procedure: monthly sales summary
CREATE OR ALTER PROCEDURE dbo.usp_MonthlySalesSummary
    @Year  INT,
    @Month INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  COUNT(DISTINCT o.Id)            AS OrderCount,
            SUM(oi.Quantity * oi.UnitPrice) AS TotalRevenue
    FROM    Orders o
    JOIN    OrderItems oi ON oi.OrderId = o.Id
    WHERE   YEAR(o.CreatedAt) = @Year AND MONTH(o.CreatedAt) = @Month;
END;
