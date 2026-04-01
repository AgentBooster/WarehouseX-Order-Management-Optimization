using System;
using System.Collections.Generic;
using System.Linq;

namespace WarehouseX.OrderManagement
{
    // Clases simuladas para el contexto de la aplicación
    public class Order
    {
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
    }

    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Stock { get; set; }
        public string Category { get; set; }
    }

    public interface IDatabase
    {
        List<Product> GetProductsByIds(IEnumerable<int> productIds);
    }

    public class OrderProcessorOptimized
    {
        private readonly IDatabase _db;

        public OrderProcessorOptimized(IDatabase db)
        {
            _db = db;
        }

        // Bucle optimizado: evita cargar desde la DB dentro del for (solución al problema N+1 select)
        public void ProcessOrders(List<Order> orders)
        {
            if (orders == null || !orders.Any())
                return;

            // 1. Recopilar todos los ProductIDs en una sola pasada y eliminar duplicados
            var productIds = orders.Select(o => o.ProductID).Distinct().ToList();

            // 2. Hacer una sola llamada a la base de datos (Bulk Fetch)
            var products = _db.GetProductsByIds(productIds).ToDictionary(p => p.ProductID);

            // 3. Procesar en memoria sin llamadas a DB iterativas
            foreach (var order in orders)
            {
                if (products.TryGetValue(order.ProductID, out var product))
                {
                    ProcessSingleOrder(order, product);
                }
                else
                {
                    Console.WriteLine($"Producto no encontrado para el pedido {order.OrderID}");
                }
            }
        }

        private void ProcessSingleOrder(Order order, Product product) 
        {
            // Lógica de procesamiento de orden
            Console.WriteLine($"Procesando pedido {order.OrderID} de {product.ProductName}");
        }
    }
}
