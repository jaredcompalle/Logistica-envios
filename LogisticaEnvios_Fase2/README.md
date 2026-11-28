# Sistema de Gestión Logística y Ruteo Dinámico de Envíos: Fase 2

Proyecto Integrador, TECNM (Estructura de Datos AED-1026 e Ingeniería de Software IFE-1015).
C# · .NET 10 · Windows Forms · Visual Studio 2026.

## Requisitos
- Visual Studio 2026 con la carga *Desarrollo de escritorio con .NET*
- SDK .NET 10 (Windows)

## Compilar y ejecutar
1. Abrir `LogisticaEnvios.sln`.
2. Establecer `LogisticaEnvios` como proyecto de inicio y pulsar F5.
   (Línea de comandos: `dotnet run --project LogisticaEnvios`.)

## Estructura
| Carpeta | Contenido |
|---|---|
| `Estructuras/` | TDAs genéricos desde cero: lista y cola enlazadas, buffers estático y dinámico, interfaces de pila y cola de prioridad |
| `Modelos/` | Entidades: NodoDistribucion, AristaConexion, Vehiculo (A); Paquete, Cliente, Pedido (B) |
| `Contratos/` | Interfaces abstractas de servicios y de las fases 3 a 6 |
| `Servicios/` | RedLogistica y Flota |
| `Presentacion/` | MainForm (editable en el diseñador) |
| `docs/` | Sección 2 del reporte y diagramas (PNG y fuente Mermaid) |

## Roles
- **Integrante A:** red logística (nodos, aristas, flota), diagrama de clases y paquetes.
- **Integrante B:** paquetes, clientes, pedidos y buffers de recepción.

Las estructuras no usan `List<T>`, `LinkedList<T>`, `Queue<T>` ni `Stack<T>`.
