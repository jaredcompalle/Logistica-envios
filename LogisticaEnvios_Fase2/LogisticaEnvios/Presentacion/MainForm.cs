using System.Text;
using LogisticaEnvios.Contratos;
using LogisticaEnvios.Estructuras;
using LogisticaEnvios.Modelos;
using LogisticaEnvios.Servicios;

namespace LogisticaEnvios.Presentacion;

/// <summary>
/// Ventana de demostración de la Fase 2: permite capturar nodos, aristas y vehículos (Integrante A),
/// clientes, pedidos y paquetes (Integrante B) y comparar los buffers de recepción estático y dinámico.
/// Los controles se editan en el diseñador (MainForm.Designer.cs); aquí solo vive la lógica.
/// </summary>
public partial class MainForm : Form
{
    // --- Integrante A
    private readonly IRedLogistica _red = new RedLogistica();
    private readonly IFlota _flota = new Flota();

    // --- Integrante B
    private readonly ListaEnlazada<Cliente> _clientes = new();
    private readonly ListaEnlazada<Pedido> _pedidos = new();
    private IBufferRecepcion<Paquete>? _bufferEstatico;
    private IBufferRecepcion<Paquete>? _bufferDinamico;

    private int _siguienteCliente = 1;
    private int _siguientePedido = 1;
    private int _siguienteGuia = 1;
    private readonly Random _azar = new();

    public MainForm()
    {
        InitializeComponent();

        cboNodoTipo.DataSource = Enum.GetValues<TipoNodo>();
        cboTipoVehiculo.DataSource = Enum.GetValues<TipoVehiculo>();
        cboPrioridad.DataSource = Enum.GetValues<PrioridadEnvio>();
    }

    // =====================================================================
    //  Utilidades de interfaz
    // =====================================================================

    /// <summary>Ejecuta una acción y muestra los errores de validación sin cerrar la aplicación.</summary>
    private void Ejecutar(Action accion)
    {
        try
        {
            accion();
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            MessageBox.Show(this, ex.Message, "Operación no válida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Informar("Error: " + ex.Message);
        }
    }

    private void Informar(string mensaje) => lblMensaje.Text = mensaje;

    /// <summary>Rellena un combo conservando la selección previa cuando sigue existiendo.</summary>
    private static void Llenar(ComboBox combo, IEnumerable<object> elementos)
    {
        object? anterior = combo.SelectedItem;
        combo.Items.Clear();
        combo.Items.AddRange(elementos.ToArray());

        if (anterior is not null && combo.Items.Contains(anterior))
            combo.SelectedItem = anterior;
        else if (combo.Items.Count > 0)
            combo.SelectedIndex = 0;
    }

    // =====================================================================
    //  Integrante A: red logística y flota
    // =====================================================================

    private void btnAgregarNodo_Click(object? sender, EventArgs e) => Ejecutar(() =>
    {
        var nodo = _red.RegistrarNodo(txtNodoNombre.Text, (TipoNodo)cboNodoTipo.SelectedItem!);
        txtNodoNombre.Clear();
        RefrescarRed();
        Informar($"Nodo registrado: {nodo}");
    });

    private void btnAgregarArista_Click(object? sender, EventArgs e) => Ejecutar(() =>
    {
        var origen = cboOrigen.SelectedItem as NodoDistribucion
            ?? throw new InvalidOperationException("Registre y seleccione un nodo de origen.");
        var destino = cboDestino.SelectedItem as NodoDistribucion
            ?? throw new InvalidOperationException("Registre y seleccione un nodo de destino.");

        _red.Conectar(origen, destino, (double)nudDistancia.Value, (double)nudTiempo.Value, chkBidireccional.Checked);
        RefrescarRed();
        Informar($"Conexión registrada: {origen.Nombre} → {destino.Nombre}" + (chkBidireccional.Checked ? " (ambos sentidos)" : ""));
    });

    private void btnAgregarVehiculo_Click(object? sender, EventArgs e) => Ejecutar(() =>
    {
        var vehiculo = new Vehiculo(txtPlaca.Text, (TipoVehiculo)cboTipoVehiculo.SelectedItem!, (double)nudCapacidad.Value);
        _flota.Registrar(vehiculo);
        txtPlaca.Clear();
        RefrescarFlota();
        Informar($"Vehículo registrado: {vehiculo.Placa}. Capacidad total de la flota: {_flota.CapacidadTotalKg:N0} kg");
    });

    private void RefrescarRed()
    {
        lstNodos.Items.Clear();
        lstAristas.Items.Clear();

        foreach (var nodo in _red.Recorrer())
        {
            lstNodos.Items.Add(nodo);
            foreach (var arista in nodo.Aristas)
                lstAristas.Items.Add(arista);
        }

        var nodos = _red.Recorrer().Cast<object>().ToArray();
        Llenar(cboOrigen, nodos);
        Llenar(cboDestino, nodos);
        Llenar(cboDestinoPaquete, nodos);
    }

    private void RefrescarFlota()
    {
        lstFlota.Items.Clear();
        foreach (var vehiculo in _flota.Recorrer())
            lstFlota.Items.Add(vehiculo);
    }

    // =====================================================================
    //  Integrante B: clientes, pedidos y paquetes
    // =====================================================================

    private void btnAgregarCliente_Click(object? sender, EventArgs e) => Ejecutar(() =>
    {
        var cliente = new Cliente(_siguienteCliente, txtClienteNombre.Text, txtClienteTelefono.Text,
            txtClienteDireccion.Text, txtClienteCP.Text);

        _clientes.AgregarAlFinal(cliente);
        _siguienteCliente++;

        txtClienteNombre.Clear();
        txtClienteTelefono.Clear();
        txtClienteDireccion.Clear();
        txtClienteCP.Clear();
        RefrescarClientes();
        Informar($"Cliente registrado: {cliente}");
    });

    private void btnCrearPedido_Click(object? sender, EventArgs e) => Ejecutar(() =>
    {
        var cliente = cboClientePedido.SelectedItem as Cliente
            ?? throw new InvalidOperationException("Registre y seleccione un cliente.");

        var pedido = new Pedido(_siguientePedido, cliente, DateTime.Now);
        _pedidos.AgregarAlFinal(pedido);
        _siguientePedido++;

        RefrescarPedidos();
        cboPedidoPaquete.SelectedItem = pedido;
        Informar($"Pedido creado: #{pedido.Id} para {cliente.Nombre}");
    });

    private void btnAgregarPaquete_Click(object? sender, EventArgs e) => Ejecutar(() =>
    {
        var pedido = cboPedidoPaquete.SelectedItem as Pedido
            ?? throw new InvalidOperationException("Cree y seleccione un pedido.");
        var destino = cboDestinoPaquete.SelectedItem as NodoDistribucion
            ?? throw new InvalidOperationException("Registre un nodo de destino en la pestaña de red logística.");

        var paquete = new Paquete(SiguienteGuia(), (double)nudPeso.Value, txtPaqueteCP.Text,
            (PrioridadEnvio)cboPrioridad.SelectedItem!, destino.Id);

        pedido.AgregarPaquete(paquete);
        _siguienteGuia++;

        RefrescarPedidos();
        Informar($"Paquete agregado: {paquete.Guia} al pedido #{pedido.Id}");
    });

    private void cboPedidoPaquete_SelectedIndexChanged(object? sender, EventArgs e) => RefrescarPaquetes();

    private void RefrescarClientes()
    {
        lstClientes.Items.Clear();
        foreach (var cliente in _clientes)
            lstClientes.Items.Add(cliente);

        Llenar(cboClientePedido, _clientes.Cast<object>());
    }

    private void RefrescarPedidos()
    {
        lstPedidos.Items.Clear();
        foreach (var pedido in _pedidos)
            lstPedidos.Items.Add(pedido);

        Llenar(cboPedidoPaquete, _pedidos.Cast<object>());
        RefrescarPaquetes();
    }

    private void RefrescarPaquetes()
    {
        lstPaquetes.Items.Clear();
        if (cboPedidoPaquete.SelectedItem is Pedido pedido)
        {
            foreach (var paquete in pedido.Paquetes)
                lstPaquetes.Items.Add(paquete);
        }
    }

    private string SiguienteGuia() => $"PAQ-{_siguienteGuia:D6}";

    // =====================================================================
    //  Integrante B: buffers de recepción
    // =====================================================================

    private void btnCrearEstatico_Click(object? sender, EventArgs e) => Ejecutar(() =>
    {
        _bufferEstatico = new BufferEstatico<Paquete>((int)nudCapacidadEstatico.Value);
        RefrescarBuffer(_bufferEstatico, lblEstadoEstatico, lstEstatico);
        Informar("Buffer estático creado.");
    });

    private void btnCrearDinamico_Click(object? sender, EventArgs e) => Ejecutar(() =>
    {
        _bufferDinamico = new BufferDinamico<Paquete>();
        RefrescarBuffer(_bufferDinamico, lblEstadoDinamico, lstDinamico);
        Informar("Buffer dinámico creado.");
    });

    private void btnEncolarEstatico_Click(object? sender, EventArgs e) => Ejecutar(() =>
        Recibir(_bufferEstatico, "estático", lblEstadoEstatico, lstEstatico));

    private void btnEncolarDinamico_Click(object? sender, EventArgs e) => Ejecutar(() =>
        Recibir(_bufferDinamico, "dinámico", lblEstadoDinamico, lstDinamico));

    private void btnDesencolarEstatico_Click(object? sender, EventArgs e) => Ejecutar(() =>
        Despachar(_bufferEstatico, "estático", lblEstadoEstatico, lstEstatico));

    private void btnDesencolarDinamico_Click(object? sender, EventArgs e) => Ejecutar(() =>
        Despachar(_bufferDinamico, "dinámico", lblEstadoDinamico, lstDinamico));

    private void Recibir(IBufferRecepcion<Paquete>? buffer, string tipo, Label estado, ListBox lista)
    {
        if (buffer is null)
            throw new InvalidOperationException($"Cree primero el buffer {tipo}.");

        var paquete = NuevoPaqueteDemo();
        buffer.Encolar(paquete);
        _siguienteGuia++; // solo se consume la guía si el paquete entró al buffer

        RefrescarBuffer(buffer, estado, lista);
        Informar($"Paquete {paquete.Guia} recibido en el buffer {tipo}.");
    }

    private void Despachar(IBufferRecepcion<Paquete>? buffer, string tipo, Label estado, ListBox lista)
    {
        if (buffer is null)
            throw new InvalidOperationException($"Cree primero el buffer {tipo}.");

        var paquete = buffer.Desencolar();
        RefrescarBuffer(buffer, estado, lista);
        Informar($"Paquete {paquete.Guia} despachado del buffer {tipo}.");
    }

    private Paquete NuevoPaqueteDemo()
    {
        double peso = Math.Round(0.5 + _azar.NextDouble() * 24.5, 1);
        var prioridad = _azar.Next(100) < 30 ? PrioridadEnvio.Express : PrioridadEnvio.Estandar;
        return new Paquete(SiguienteGuia(), peso, "20000", prioridad, 1);
    }

    private static void RefrescarBuffer(IBufferRecepcion<Paquete>? buffer, Label estado, ListBox lista)
    {
        lista.Items.Clear();
        if (buffer is null)
        {
            estado.Text = "Sin crear";
            return;
        }

        string capacidad = buffer.Capacidad?.ToString() ?? "sin límite";
        estado.Text = $"{buffer.Cantidad} paquetes (capacidad: {capacidad}) | memoria estimada: {buffer.MemoriaEstimadaBytes:N0} bytes";

        foreach (var paquete in buffer.Recorrer())
            lista.Items.Add(paquete);
    }

    private void btnComparar_Click(object? sender, EventArgs e)
    {
        int[] capacidades = { 10, 100, 1000, 10000 };
        int[] porcentajes = { 10, 50, 100 };

        var texto = new StringBuilder();
        texto.AppendLine("Modelo (64 bits): arreglo = 24 B + 8 B por casilla | nodo enlazado = 32 B | contenedor = 40 B");
        texto.AppendLine();
        texto.AppendLine($"{"Capacidad",10} {"Ocupación",10} {"Estático (B)",14} {"Dinámico (B)",14}   Menor consumo");
        texto.AppendLine(new string('-', 70));

        foreach (int capacidad in capacidades)
        {
            foreach (int porcentaje in porcentajes)
            {
                int ocupados = capacidad * porcentaje / 100;
                long estatico = ModeloMemoria.Estatico(capacidad);
                long dinamico = ModeloMemoria.Dinamico(ocupados);
                string ganador = estatico <= dinamico ? "Estático" : "Dinámico";
                texto.AppendLine($"{capacidad,10} {porcentaje + "%",10} {estatico,14:N0} {dinamico,14:N0}   {ganador}");
            }
        }

        texto.AppendLine();
        texto.AppendLine("Conclusión: el dinámico gana mientras la ocupación sea menor a ~25 % de la capacidad;");
        texto.AppendLine("el estático gana cuando el buffer se usa casi lleno (tiene volumen predecible) y evita");
        texto.AppendLine("reservar un nodo por paquete. Para andén de recepción con volumen acotado se recomienda");
        texto.AppendLine("el estático; para picos impredecibles, el dinámico.");

        txtMemoria.Text = texto.ToString();
        Informar("Comparación de memoria calculada.");
    }
}
