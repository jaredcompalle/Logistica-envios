---
title: "Sección 2. Arquitectura y Modelado de Tipos de Datos Abstractos (TDA)"
subtitle: "Proyecto Integrador: Sistema de Gestión Logística y Ruteo Dinámico de Envíos"
author: "Integrante A: [Nombre completo] · Integrante B: [Nombre completo]"
---

# 2.1 Introducción y alcance

Este documento corresponde a la Fase 2 del proyecto integrador (Estructura de Datos AED-1026 e Ingeniería de Software IFE-1015, TECNM). Entregable: repositorio base con interfaces abstractas y diagrama de arquitectura. La solución se programó en C# (.NET 10, Windows Forms, Visual Studio 2026) y su ventana principal es editable desde el diseñador.

| Integrante | Responsabilidades en la Fase 2 | Apartados |
|---|---|---|
| A | Diagrama de clases del dominio logístico y paquetes; TDAs de nodos de distribución, aristas de conexión vial y flota vehicular con memoria dinámica | 2.2, 2.3 |
| B | TDAs de paquetes, clientes y pedidos; buffers de recepción estático y dinámico con justificación de consumo de memoria | 2.4, 2.5 |

# 2.2 Arquitectura global

El sistema se organiza en cinco paquetes con dependencias en un solo sentido (sin ciclos): **Presentacion** → **Servicios** → **Contratos** → **Modelos** → **Estructuras**.

![Diagrama de paquetes y arquitectura](docs/diagramas/arquitectura.png)

| Paquete | Contenido | Responsable |
|---|---|---|
| Estructuras | NodoEnlazado, ListaEnlazada, ColaEnlazada, BufferEstatico, BufferDinamico, ModeloMemoria; interfaces ICola, IPila, IColaPrioridad, IListaEnlazada, IBufferRecepcion | A y B |
| Modelos | NodoDistribucion, AristaConexion, Vehiculo (A); Paquete, Cliente, Pedido (B); enumeraciones | A y B |
| Contratos | IRedLogistica, IFlota, IRutaOptima, IIndiceGuias, IAlgoritmoOrdenamiento, IOperacionReversible | A y B |
| Servicios | RedLogistica, Flota | A |
| Presentacion | MainForm (Windows Forms) | A y B |

Todas las estructuras se implementan desde cero: no se usan `List<T>`, `LinkedList<T>`, `Queue<T>` ni `Stack<T>`. Los `foreach` recorren nuestras propias listas mediante un enumerador sobre los nodos.

![Diagrama de clases de las estructuras base](docs/diagramas/clases_estructuras.png)

# 2.3 Parte A: TDAs de la red logística y la flota

![Diagrama de clases del dominio logístico (Integrante A)](docs/diagramas/clases_integrante_a.png)

**NodoDistribucion** representa un vértice (almacén central, centro de acopio o domicilio). Contiene su lista de adyacencia como `ListaEnlazada<AristaConexion>`, por lo que la memoria crece solo con las conexiones registradas: O(V + E), frente a O(V²) de una matriz de adyacencia en una red dispersa como la de reparto.

**AristaConexion** es una arista dirigida e inmutable con distancia (km) y tiempo (min). La distancia será el peso de Dijkstra en la Fase 5. Rechaza bucles, pesos no positivos y nodos nulos.

**Vehiculo** y **Flota** controlan la carga útil. La flota se guarda en una lista enlazada, de modo que registrar vehículos es O(1) y buscar por placa o por capacidad libre es O(n), con n pequeño. La Fase 3 usará `ObtenerDisponibleConCapacidad` para asignar carga desde la cola de prioridad.

**RedLogistica** valida los tramos antes de modificar el grafo, de modo que una conexión bidireccional nunca queda a medias.

| Operación | Complejidad |
|---|---|
| Registrar nodo / vehículo | O(1) más verificación de duplicados O(n) |
| Conectar nodos | O(grado del nodo) por la verificación de duplicados |
| Recorrer aristas de un nodo | O(grado) |
| Buscar nodo por Id / vehículo por placa | O(n) |

# 2.4 Parte B: TDAs de paquetes, clientes y pedidos

![Diagrama de clases de paquetería y buffers (Integrante B)](docs/diagramas/clases_integrante_b.png)

**Paquete** se identifica por su número de guía (clave del índice ABB/Hash de la Fase 4), tiene peso, código postal (5 dígitos), prioridad (Estándar/Express) y estado. Referencia su destino solo por `IdNodoDestino`, para que el módulo de paquetería no dependa de la red logística.

**Cliente** guarda nombre, teléfono, dirección y código postal, todos validados.

**Pedido** agrupa paquetes en una lista enlazada. Calcula el peso total, su prioridad (Express si algún paquete lo es) y bloquea cambios no permitidos: no admite guías repetidas ni paquetes nuevos fuera del estado *Creado*, y no se despacha sin paquetes.

Las entradas inválidas lanzan `ArgumentException` o `InvalidOperationException` con mensaje en español; la interfaz las captura y las muestra sin cerrarse.

# 2.5 Buffers de recepción: estático vs. dinámico y consumo de memoria

Ambos buffers implementan `IBufferRecepcion<T>` (cola FIFO con capacidad y memoria estimada), por lo que son intercambiables.

* **Estático (`BufferEstatico<T>`)**: arreglo circular de capacidad fija. Reserva toda la capacidad desde el inicio; encolar y desencolar son O(1) y rechaza paquetes cuando se llena.
* **Dinámico (`BufferDinamico<T>`)**: cola de nodos enlazados sin límite fijo. Cada paquete paga un nodo; encolar y desencolar son O(1).

**Modelo de memoria** (proceso de 64 bits del CLR; estimación comparativa, sin contar los paquetes, idénticos en ambos casos):

* Referencia a objeto: 8 bytes. Cabecera de arreglo: 24 bytes. Nodo enlazado: 32 bytes. Objeto contenedor: 40 bytes.
* Estático: `40 + 24 + 8·c` bytes, con c = capacidad (fijo).
* Dinámico: `40 + 32·n` bytes, con n = paquetes almacenados.

| Capacidad | Ocupación | Estático (B) | Dinámico (B) | Menor consumo |
|--:|--:|--:|--:|---|
| 10 | 10 % | 144 | 72 | Dinámico |
| 10 | 50 % | 144 | 200 | Estático |
| 10 | 100 % | 144 | 360 | Estático |
| 100 | 10 % | 864 | 360 | Dinámico |
| 100 | 50 % | 864 | 1,640 | Estático |
| 100 | 100 % | 864 | 3,240 | Estático |
| 1,000 | 10 % | 8,064 | 3,240 | Dinámico |
| 1,000 | 50 % | 8,064 | 16,040 | Estático |
| 1,000 | 100 % | 8,064 | 32,040 | Estático |
| 10,000 | 10 % | 80,064 | 32,040 | Dinámico |
| 10,000 | 50 % | 80,064 | 160,040 | Estático |
| 10,000 | 100 % | 80,064 | 320,040 | Estático |

**Punto de equilibrio.** El dinámico consume menos mientras `40 + 32·n < 64 + 8·c`, es decir, n < (24 + 8·c)/32 ≈ c/4: por debajo de aproximadamente 25 % de ocupación. Por encima, el estático es más económico porque no paga 32 bytes de nodo por paquete.

**Decisión.** Para el andén de recepción, donde el volumen por turno es acotado y se opera cerca de la capacidad, se recomienda el buffer **estático** (menos memoria, memoria contigua y sin presión sobre el recolector de basura). Para picos impredecibles o muy bajos en promedio, el **dinámico**. La aplicación permite crear ambos, recibir y despachar paquetes y calcular esta tabla.

# 2.6 Interfaces abstractas para las fases siguientes

| Interfaz | Fase | Responsable |
|---|---|---|
| IColaPrioridad<T> | 3 (despacho express vs. estándar) | B |
| IPila<T>, IOperacionReversible | 3 (auditoría y reversión) | B |
| IIndiceGuias<TValor> | 4 (ABB o Tabla Hash) | B |
| IRutaOptima | 5 (Dijkstra y camino mínimo) | A y B |
| IAlgoritmoOrdenamiento<T> | 6 (QuickSort y banco de pruebas) | A y B |

# 2.7 Cómo abrir y ejecutar

1. Abrir `LogisticaEnvios.sln` en Visual Studio 2026 (carga de trabajo *Desarrollo de escritorio con .NET*, SDK .NET 10).
2. Para editar la ventana, abrir `Presentacion/MainForm.cs` en el diseñador (clic derecho, *Ver diseñador*).
3. Ejecutar con F5. Pestañas: *Red logística* (nodos, aristas, flota), *Paquetería* (clientes, pedidos, paquetes) y *Buffers de recepción*.
