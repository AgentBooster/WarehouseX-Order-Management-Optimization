# Resumen Reflexivo - Uso de Microsoft Copilot en WarehouseX

Durante el desarrollo de la optimización del sistema de WarehouseX, Microsoft Copilot desempeñó un rol fundamental como asistente técnico analítico y estructurado. 

En la primera etapa de planificación, me ayudó a elaborar un borrador integral de las recomendaciones, guiándome para enfocarme sistemáticamente en la resolución del problema N+1, un cuello de botella recurrente. Para la optimización de base de datos, Copilot no sólo reestructuró la forma de implementar un `INNER JOIN` óptimo, sino que anticipó la necesidad de definir índices (usando sentencias condicionales `INCLUDE`) que logran grandes reducciones en las cargas de lectura y tiempos de respuesta.

A la hora de optimizar la aplicación, la inteligencia artificial analizó con gran agudeza el código fuente original permitiéndome reemplazar bucles anidados dependientes de la DB por una única lectura tipo *bulk fetch*, llevando todo directamente a diccionarios en memoria.

Finalmente, en la fase de resolución de incidencias, propuso escenarios tipo *edge case* (como compras con pedidos negativos) y cubrió todas las posibles fisuras, sugiriendo bloques `try-catch` eficaces para detener las interrupciones críticas (como `ArgumentNullException`) del sistema de envíos de la empresa, lo cual concluyó en una solución robusta y lista para producción.
