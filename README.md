# ZonaFitOrianna

**Nombre:** Orianna Dayanara Calcaño Reyes
**Matrícula:** 2025-2695

## Descripción del programa

Este programa es un formulario de inscripción para el gimnasio ZonaFitOrianna, hecho en C# con Windows Forms. En él se escriben los datos del cliente, se elige un plan, los servicios adicionales y la forma de pago. Al presionar el botón Calcular, el programa calcula el subtotal, el descuento o recargo y el total a pagar. Si falta algún dato, muestra un mensaje de validación.

## Datos de entrada

- Nombre completo
- Teléfono
- Edad
- Plan (Básico, Estándar o Premium)
- Servicios adicionales (Entrenador personal, Casillero, Clases de spinning)
- Forma de pago (Efectivo, Tarjeta o Transferencia)

## Proceso

1. Se verifica que el nombre y el teléfono no estén vacíos y que se haya elegido un plan y una forma de pago.
2. Se suma el precio del plan más los servicios para obtener el subtotal.
3. Se aplica la forma de pago: efectivo tiene 5% de descuento, tarjeta tiene 3% de recargo y transferencia no tiene ninguno.
4. Se calcula el total: subtotal - descuento + recargo.

## Salida

El programa muestra el subtotal, el descuento, el recargo y el total a pagar, con dos decimales.

## Capturas del formulario

### Formulario con los datos del cliente

En esta captura se ve el formulario con el encabezado, los datos del cliente (nombre, teléfono y edad) y los grupos de Plan, Servicios y Forma de pago ya llenos. Se eligió el plan Estándar, los servicios Casillero y Clases de spinning y el pago en efectivo. Todavía no se ha presionado el botón Calcular, por eso el resumen no aparece.

![Formulario](imagenes/foto%201.png)

### Mensaje de validación

En esta captura se dejó el campo del teléfono vacío y se presionó Calcular. El programa no hace el cálculo y muestra el mensaje "Ingrese el teléfono." para avisar que falta un dato obligatorio.

![Mensaje de validación](imagenes/foto%203.png)

### Cálculo realizado

En esta captura los datos están completos y se presionó Calcular. Aparece el panel de resumen con el subtotal (RD$ 2,600.00), el descuento del 5% por pagar en efectivo (RD$ 130.00), el recargo (RD$ 0.00) y el total a pagar (RD$ 2,470.00).

![Cálculo realizado](imagenes/foto%202.png)
