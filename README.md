# Contexto:

# **Introducción a la actividad**

Este curso te ha enseñado las habilidades que un desarrollador backend necesita para optimizar el rendimiento y asegurar la escalabilidad con la ayuda de Microsoft Copilot. Para concluir el curso, trabajarás en un proyecto de optimización del rendimiento dividido en cuatro actividades. En esta primera actividad, desarrollará un plan estratégico que describa las optimizaciones que implementará. Así se asegurará de estructurar su enfoque de forma eficaz y de aplicar metódicamente las mejoras de rendimiento correctas.

Esta es la primera actividad del proyecto, dándole la oportunidad de planificar sus optimizaciones SQL, las mejoras de rendimiento de la aplicación, las estrategias de depuración y las recomendaciones del sistema a largo plazo antes de la implementación.

# **Instrucciones de la actividad**

## **Paso 1: Revisar el escenario**

Para comenzar, revise el siguiente escenario:

WarehouseX, una empresa líder en logística, se enfrenta a cuellos de botella de rendimiento en su sistema de gestión de pedidos. La empresa confía en un sistema complejo para gestionar los pedidos, el inventario y el seguimiento en tiempo real. Sin embargo, el aumento del tráfico y del volumen de datos ha provocado lentitud en las consultas a la base de datos, ineficacia en la lógica de la aplicación y problemas de depuración. Todo ello está provocando retrasos en el procesamiento de pedidos e inestabilidad del sistema.

Como especialista en optimización del rendimiento, su tarea consiste en desarrollar un plan estratégico para mejorar la eficiencia del sistema antes de aplicar las optimizaciones. Este plan guiará las próximas mejoras de rendimiento en las consultas SQL, el código de la aplicación y las estrategias de depuración.

Deberá **esbozar un plan de optimización estructurado** para abordar los siguientes problemas:

* **Algunas consultas que recuperan datos de pedidos y productos tardan más de lo esperado, y la base de datos tiene altas cargas de lectura y escritura, lo que afecta al rendimiento de la base de datos**  
* **Las ineficiencias del código de la aplicación, incluidas las llamadas redundantes a la base de datos y la lógica no optimizada, aumentan los tiempos de respuesta y ralentizan el procesamiento de los pedidos.**  
* **Los errores no gestionados y la falta de validación de casos extremos provocan caídas del sistema e inestabilidad, lo que interrumpe la ejecución de los pedidos.**  
* **La falta de estrategias proactivas de supervisión y optimización conduce a problemas recurrentes de rendimiento a medida que el sistema se amplía.**

Su plan final debe responder a las siguientes preguntas

* **¿Qué optimizaciones puede ser necesario aplicar?**  
* **¿Dónde y cómo le ayudará Copilot?**  
* **¿Cómo se medirán las mejoras?**

## **Paso 2: Esbozar el plan de optimización**

En un documento aparte, comience a esbozar su plan de optimización. Utilice Microsoft Copilot cuando proceda para elaborar y perfeccionar su plan. Asegúrese de abordar lo siguiente:

1. **Optimización de consultas SQL**  
   * Identifique qué estrategias podrían mejorar la velocidad de las consultas.  
   * Sugiera técnicas de optimización que se puedan utilizar en consultas que estén causando retrasos en la recuperación de datos de pedidos y productos.  
   * Especifique cómo optimizar las operaciones JOIN en las consultas de bases de datos.  
   * Determinar cómo se utilizarán los planes de ejecución para medir las mejoras.  
2. **Mejoras en el rendimiento de la aplicación**  
   * Determinar los posibles puntos de retraso en el flujo de la aplicación que podrían causar ralentizaciones en la ejecución.  
   * Recomendar estrategias para mejorar el flujo lógico dentro de la aplicación para evitar cuellos de botella en el rendimiento.  
   * Proponer mejoras para los procesos de lectura/escritura de datos para conseguir un mejor rendimiento.  
   * Definir métricas de rendimiento clave para realizar un seguimiento antes y después de la optimización.  
3. **Depuración y resolución de errores**  
   * Identificar los tipos de errores y bloqueos que pueden producirse en un sistema de procesamiento de pedidos.  
   * Especificar los Casos extremos que pueden causar errores o bloqueos.  
   * Esbozar estrategias de depuración utilizando las sugerencias basadas en IA de Copilot para detectar y resolver estos errores.  
   * Defina métodos de validación para garantizar que todos los problemas se resuelven por completo.  
4. **Estrategias de rendimiento a largo plazo**  
   * Documente estrategias para mantener la eficiencia del sistema.  
   * Defina futuros puntos de control de la optimización (por ejemplo, herramientas de supervisión del rendimiento y revisiones programadas de las consultas).  
   * Sugiera oportunidades de automatización adicionales en las que Copilot pueda ayudarle.

## **Paso 3: Guarde su trabajo**

Al final de esta actividad, tendrá un plan de optimización que podrá utilizar en las próximas actividades y que enviará para su revisión y comentarios. Guarde su plan. Este trabajo se ampliará en la Actividad 2, en la que optimizará las consultas SQL con Copilot.

# **Introducción de la actividad**

Esta es la segunda actividad del proyecto. En esta actividad, optimizarás una consulta SQL para mejorar el rendimiento de la base de datos. Utilizando Microsoft Copilot, detectarás ineficiencias, aplicarás indexación y reestructuración de consultas basadas en IA, y medirás las mejoras de rendimiento utilizando planes de ejecución.

# **Instrucciones de la actividad**

## **Paso 1: Revisar el escenario**

Para comenzar, revise el siguiente escenario:

Usted es administrador de la base de datos de **WarehouseX**, una empresa de logística que experimenta problemas con las consultas a la base de datos. Algunas consultas que recuperan datos de pedidos y productos tardan más de lo esperado, lo que provoca retrasos en el procesamiento de pedidos y actualizaciones de inventario. Además, la base de datos tiene altas cargas de lectura y escritura, y las consultas ineficientes pueden estar causando cuellos de botella.

Su tarea consiste en optimizar las consultas relacionadas con la recuperación de datos de productos y pedidos. A partir de su plan de optimización, ha identificado que la indexación, el uso de uniones apropiadas y la escritura eficiente de consultas son estrategias clave para abordar estos problemas.

Sus objetivos:

* Identificar las consultas no optimizadas utilizando **Copilot**.  
* Aplicar sugerencias de indexación y reestructuración de consultas.  
* Comparar los planes de ejecución antes y después de la optimización.

## **Paso 2: Analizar la consulta SQL proporcionada**

La base de datos del almacén contiene una tabla **Productos** y una tabla **Pedidos**. A continuación se muestra una consulta SQL no optimizada utilizada para recuperar datos de ventas de productos:

**SELECT p.ProductName, SUM(o.Quantity) AS TotalSold**  
**FROM Orders o**  
**JOIN Products p ON o.ProductID \= p.ProductID**  
**WHERE p.Category \= 'Electronics'**  
**GROUP BY p.ProductName**

**ORDER BY TotalSold DESC;**

Utilice Copilot para detectar ineficiencias en esta consulta.

## **Paso 3: Aplicar las sugerencias de optimización de Copilot**

Utilice **Copilot** para recomendar y aplicar

* Estrategias de indexación para mejorar el rendimiento.  
* Técnicas de reestructuración de consultas para mejorar la eficiencia.  
* Formas alternativas de recuperar datos agregados más rápidamente.

## **Paso 4: Guarde su trabajo**

Al final de esta actividad, tendrá una consulta SQL optimizada. Usted enviará esta consulta para su revisión y retroalimentación. En las próximas actividades, continuará optimizando este programa.

# **Actividad Introducción**

Esta es la tercera actividad del proyecto. Ahora que has optimizado una consulta SQL, mejorarás el rendimiento de la aplicación de gestión de inventario WarehouseX. Usando Microsoft Copilot, identificarás patrones de código ineficientes, optimizarás bucles y operaciones de E/S, y refactorizarás una llamada a método redundante.

# **Instrucciones de la Actividad**

## **Paso 1: Revisar el escenario**

Para comenzar, revise el siguiente escenario:

WarehouseX ha reportado tiempos de respuesta lentos en su sistema de procesamiento de pedidos. El código actual de la aplicación contiene:

* Bucles ineficientes que ralentizan la ejecución.  
* Llamadas redundantes a la base de datos que provocan cuellos de botella.  
* Operaciones de E/S no optimizadas que afectan al rendimiento.

Su tarea es optimizar el código de la aplicación para mejorar el rendimiento del procesamiento de pedidos. A partir de su plan de optimización, ha identificado que abordar los bucles ineficientes, reducir las llamadas redundantes a la base de datos y optimizar las operaciones de E/S son estrategias clave para resolver estos problemas.

Su objetivo:

* Identificar las ineficiencias utilizando **Copilot**.  
* Implementar las optimizaciones de Copilot para mejorar el rendimiento.

## **Paso 2: Analizar el código de aplicación proporcionado**

A continuación se muestra un **bucle ineficiente** utilizado para procesar pedidos:

1

2

3

4

5

Utilice **Copilot** para optimizarlo reduciendo las consultas redundantes.

## **Paso 3: Aplicar las sugerencias de optimización de Copilot**

Utilice **Copilot** para recomendar y aplicar eficiencias al código para mejorar el rendimiento.

## **Paso 4: Guarde su trabajo**

Al final de esta actividad, tendrá un bucle mejorado. Usted enviará este código para su revisión y retroalimentación. En próximas actividades, depurará este programa.

# **Introducción de la actividad**

Esta es la cuarta actividad del proyecto. Ahora que la aplicación está optimizada, es hora de depurar los problemas que puedan causar inestabilidad. Utilizarás Copilot para detectar errores de sintaxis, lógicos y de tiempo de ejecución, aplicando correcciones y manejando casos extremos.

# **Instrucciones de la actividad**

## **Paso 1: Revisar el escenario**

Para comenzar, revise el siguiente escenario:

WarehouseX ha reportado los siguientes problemas:

* Errores de referencia Nulo durante el procesamiento de pedidos.  
* Excepciones no capturadas que causan caídas de la aplicación.  
* Casos extremos que no se gestionan correctamente.

Su tarea es mejorar la estabilidad y fiabilidad del sistema de procesamiento de pedidos. FROM su plan de optimización, ha identificado las siguientes estrategias de optimización:

* Implementar comprobaciones y validaciones de nulos exhaustivas para todos los campos y entradas críticos para evitar errores de referencia nula durante el procesamiento de pedidos.  
* Asegurar un completo manejo de excepciones para gestionar errores inesperados y prevenir caídas de la aplicación.  
* Identificar y definir Casos extremos e implementar la lógica adecuada para gestionarlos eficazmente.

Su objetivo:

* Utilizar **Copilot** para detectar y resolver estos problemas utilizando las estrategias que haya definido en su plan de optimización.

## **Paso 2: Depurar el código proporcionado**

Analice la siguiente función no resistente:

1

2

3

4

5

6

Utilice **Copilot** para detectar y solucionar

* **Posibles excepciones de referencia nula**  
* **Validación de la disponibilidad de existencias**  
* **Mejoras en la gestión de errores**

## **Paso 3: Aplicar las sugerencias de depuración de Copilot**

Utilice **Copilot** para recomendar y aplicar eficiencias para Implementar **comprobaciones** y validaciones **de nulos**:

1

2

3

4

## **Paso 4: Guarde su trabajo**

Al final de esta actividad, tendrá una función depurada. Usted enviará este código para su revisión y retroalimentación. A continuación, preparará y enviará el trabajo que ha estado realizando en las últimas cuatro actividades.

