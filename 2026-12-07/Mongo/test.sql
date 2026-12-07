SELECT *
FROM dbo.Products p
INNER JOIN dbo.OrderProducts op ON op.productId = p.Id
INNER JOIN dbo.Orders o ON op.OrderId = o.Id
WHERE p.Price > 250 AND (o.OrderDate > '2026' OR o.IsPaid = true)