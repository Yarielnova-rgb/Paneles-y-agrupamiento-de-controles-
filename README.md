# Pizzería La Toscana - Registro de pedidos

Actividad de **Programación Básica**: paneles y agrupamiento de controles en C# con Windows Forms.

## Datos del estudiante

- **Nombre:** Yariel Israel Nova Moreta
- **Matrícula:** 2025-0306
- **Profesor:** Gamalier Reyes del Carmen
- **Asignatura:** Programación Básica

## Descripción del programa

La pizzería La Toscana anotaba sus pedidos a mano y a menudo cobraba mal. Esta aplicación de escritorio permite registrar los datos del cliente, el tamaño de la pizza, los ingredientes extra y el tipo de entrega, y calcula automáticamente el subtotal, el descuento, el recargo y el total a pagar.

El formulario organiza sus controles con `Panel` y `GroupBox`:

| Contenedor | Nombre | Controles que agrupa |
|---|---|---|
| Panel | `pnlEncabezado` | Título y subtítulo |
| GroupBox | `grpCliente` | `txtNombre`, `txtTelefono`, `nudCantidad` |
| GroupBox | `grpTamano` | `rbPersonal`, `rbMediana`, `rbFamiliar` |
| GroupBox | `grpExtras` | `chkQueso`, `chkPepperoni`, `chkVegetales` |
| GroupBox | `grpEntrega` | `rbLlevar`, `rbDomicilio`, `rbLocal` |
| Panel | `pnlResumen` | `lblSubtotal`, `lblDescuento`, `lblRecargo`, `lblTotal` |
| Panel | `pnlBotones` | `btnCalcular`, `btnLimpiar`, `btnSalir` |

### Comportamiento

- `grpExtras` permanece deshabilitado hasta que se elige un tamaño.
- `pnlResumen` permanece oculto hasta que se realiza un cálculo válido.
- `btnCalcular` valida que el nombre y el teléfono no estén vacíos y que haya un tamaño y un tipo de entrega seleccionados.
- La cantidad se captura con un `NumericUpDown` (mínimo 1, máximo 20).
- `btnLimpiar` devuelve el formulario a su estado inicial.
- `btnSalir` pide confirmación con un `MessageBox` antes de cerrar.

## Datos de entrada, proceso y salida

### Entrada

- Nombre completo del cliente
- Teléfono
- Cantidad de pizzas (1 a 20)
- Tamaño (uno): Personal, Mediana o Familiar
- Ingredientes extra (opcionales): Queso extra, Pepperoni, Vegetales
- Tipo de entrega (uno): Para llevar, A domicilio o En el local

### Proceso

Tabla de valores:

| Concepto | Opción | Valor |
|---|---|---|
| Tamaño | Personal | RD$ 250 |
| Tamaño | Mediana | RD$ 450 |
| Tamaño | Familiar | RD$ 700 |
| Extra (por pizza) | Queso extra | RD$ 80 |
| Extra (por pizza) | Pepperoni | RD$ 100 |
| Extra (por pizza) | Vegetales | RD$ 60 |
| Entrega | Para llevar | 5 % de descuento |
| Entrega | A domicilio | Recargo fijo de RD$ 150 |
| Entrega | En el local | Sin cambio |

Fórmulas:

```
subtotal = (tamaño + ingredientes extra) × cantidad
total    = subtotal - descuento + recargo
```

### Salida

Se muestran, con dos decimales, el **subtotal**, el **descuento**, el **recargo** y el **total a pagar**.

Ejemplo: 2 pizzas medianas con queso extra y pepperoni, para llevar:

- Subtotal: RD$ 1,260.00
- Descuento: RD$ 63.00
- Recargo: RD$ 0.00
- **Total: RD$ 1,197.00**

## Capturas del formulario

### Estado inicial

<img width="800" height="629" alt="image" src="https://github.com/user-attachments/assets/3168bf42-6c48-4b93-a5e7-6b831208d398" />


### Con un cálculo realizado

<img width="793" height="628" alt="image" src="https://github.com/user-attachments/assets/a64950a4-5dda-41aa-bea9-3eea8b830330" />


### Con un mensaje de validación

<img width="796" height="624" alt="image" src="https://github.com/user-attachments/assets/b69bac9f-b83f-4a49-90ae-4092962e91e8" />


## Cómo ejecutar el proyecto

1. Clona el repositorio.
2. Abre el archivo de solución (`.sln`) con Visual Studio.
3. Presiona `F5` para compilar y ejecutar.

## Tecnologías

- C#
- Windows Forms (.NET Framework)
- Visual Studio
