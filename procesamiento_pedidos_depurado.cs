using System;
using System.Collections.Generic;

namespace WarehouseX.OrderManagement
{
    public class OrderProcessorDebugged
    {
        // Función depurada con validaciones de nulos y control exhaustivo de excepciones (Actividad 4)
        public bool ProcessSingleOrder(Order order, Product product)
        {
            try
            {
                // Validación estricta de referencias nulas para evitar caídas
                if (order == null)
                {
                    throw new ArgumentNullException(nameof(order), "El registro de pedido recibido es NULO.");
                }
                if (product == null)
                {
                    throw new ArgumentNullException(nameof(product), "El registro de producto asociado no existe o es NULO en base de datos.");
                }

                // Validaciones de casos extremos y disponibilidad de existencias (Stock)
                if (order.Quantity <= 0)
                {
                    throw new ArgumentException("La cantidad del pedido solicitada debe ser estrictamente mayor a 0.", nameof(order.Quantity));
                }
                if (product.Stock < order.Quantity)
                {
                    throw new InvalidOperationException($"Stock insuficiente. Stock actual: {product.Stock}, Solicitado: {order.Quantity}.");
                }

                // Ejecutar actualización de inventario lógico
                product.Stock -= order.Quantity;

                // Continuar flujo adicional de confirmación exitosa...
                Console.WriteLine($"[ÉXITO] Procesado ID de pedido {order.OrderID}. Nuevo stock: {product.Stock}");
                return true;
            }
            catch (ArgumentNullException ex)
            {
                Console.Error.WriteLine($"[ERROR] Null Reference en flujo de la aplicación: {ex.Message}");
                // Retornar manejo controlado de fallos
                return false;
            }
            catch (ArgumentException ex)
            {
                Console.Error.WriteLine($"[ERROR] Edge Case Lógico detectado: {ex.Message}");
                return false;
            }
            catch (InvalidOperationException ex)
            {
                Console.Error.WriteLine($"[ERROR] Operación rechazada: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                // Captura genérica de última línea para atrapar excepciones de red, entre otros, antes de cerrar el hilo
                Console.Error.WriteLine($"[CRÍTICO] Fallo catastrófico no documentado: {ex.Message}");
                return false;
            }
        }
    }
}
