-- Creación de índices necesarios sugeridos (Comentado para estructura)
-- CREATE NONCLUSTERED INDEX IX_Products_Category_ProductName ON Products(Category) INCLUDE (ProductName);
-- CREATE NONCLUSTERED INDEX IX_Orders_ProductID_Quantity ON Orders(ProductID) INCLUDE (Quantity);

-- Consulta optimizada
SELECT 
    p.ProductName, 
    SUM(o.Quantity) AS TotalSold
FROM Orders o
INNER JOIN Products p ON o.ProductID = p.ProductID
WHERE p.Category = 'Electronics'
GROUP BY p.ProductName
ORDER BY TotalSold DESC;
