using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFCola
{
    public partial class Form1 : Form
    {

        private void lblMensaje_Click(object sender, EventArgs e)
        {

        }



        // NUEVA DECLARACIÓN: Diccionario para manejar múltiples colas
        private Dictionary<string, Queue<string>> colasPorMotivo = new Dictionary<string, Queue<string>>();

        // Se mantiene la lista de historial
        private List<string> historialAtendidos = new List<string>();
        private int contadorClientes = 0;

        public Form1()
        {
            InitializeComponent();
            InicializarComponentesExtra();
        }

        private void InicializarComponentesExtra()
        {
            colasPorMotivo.Clear();
            string[] motivos = new string[]
            {
                "Consulta de notas",
                "Inscripcion de asignaturas",
                "Descarga de materiales",
            };
            cmbTipoSolictud.Items.Clear();

            foreach (string motivo in motivos)
            {
                cmbTipoSolictud.Items.Add(motivo);

                colasPorMotivo.Add(motivo, new Queue<string>());

            }
            cmbTipoSolictud.SelectedIndex = 0;
            lblMensaje.Text = "Sistema de Colas Multiples iniciado.";
            
        }
          

        // =========================================================================
        // ENCOLAR SOLICITUDES (Enqueue)
        // =========================================================================
        private void btnEncolar_Click_1(object sender, EventArgs e)
        {
            try
            {
                

                if (string.IsNullOrWhiteSpace(txtUsuarioID.Text))
                    throw new Exception("El nombre del cliente no puede estar vacío.");

                string motivo = cmbTipoSolictud.SelectedItem.ToString();
                if (cmbTipoSolictud.SelectedIndex == -1 || !colasPorMotivo.ContainsKey(motivo))
                    throw new Exception("Motivo de visita no válido o no inicializado.");

                // Generar datos (ID, nombre, etc.)
                contadorClientes++;
                string clienteID = $"#{contadorClientes:D3}";
                string nombre = txtUsuarioID.Text.Trim();
                string clienteData = $"{clienteID} - {nombre} (Motivo: {motivo})";

                // **CAMBIO CLAVE: Encolar usando la clave (motivo)**
                colasPorMotivo[motivo].Enqueue(clienteData);

                lblMensaje.Text = $"Cliente {nombre} agregado a la cola de {motivo}.";
                txtUsuarioID.Clear();
                MostrarEstadoCola();
            }
            catch (Exception ex)
            {
                // ... (Manejo de excepciones) ...
                MessageBox.Show(ex.Message, "Error de Ingreso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblMensaje.Text = $"Error: {ex.Message}";
                txtUsuarioID.Focus();
            }
        }

        // =========================================================================
        // ATENDER SOLICITUDES (Dequeue)
        // =========================================================================

        private void btnAtender_Click_1(object sender, EventArgs e)
        {
            try
            {
                // 1. IDENTIFICAR EL MOTIVO A ATENDER
                if (cmbTipoSolictud.SelectedIndex == -1)
                {
                    throw new Exception("Por favor, seleccione el MOTIVO de la cola que desea atender en el menú desplegable.");
                }

                string motivoAtendido = cmbTipoSolictud.SelectedItem.ToString();

                // 2. VERIFICAR SI LA COLA EXISTE (debería existir si está inicializada)
                if (!colasPorMotivo.ContainsKey(motivoAtendido))
                {
                    throw new InvalidOperationException($"La cola para el motivo '{motivoAtendido}' no existe o no ha sido inicializada.");
                }

                Queue<string> cola = colasPorMotivo[motivoAtendido];

                // 3. COMPROBAR SI LA COLA ESPECÍFICA ESTÁ VACÍA
                if (cola.Count == 0)
                {
                    throw new InvalidOperationException($"La cola de '{motivoAtendido}' está vacía. No hay clientes pendientes en este momento.");
                }

                // 4. DESENCOLAR (Dequeue) al cliente específico
                string clienteAtendido = cola.Dequeue();

                // 5. REGISTRAR HISTORIAL y diferenciar por atención (opcional: puedes solo guardar el string)
                historialAtendidos.Add($"[ATENDIDO: {motivoAtendido}] - {clienteAtendido}");

                lblMensaje.Text = $"Cliente Atendido de la COLA {motivoAtendido}: {clienteAtendido}";

                MostrarEstadoCola(); // Actualiza la vista
            }
            catch (InvalidOperationException ex)
            {
                // Captura la excepción de cola específica vacía
                MessageBox.Show(ex.Message, "Cola Específica Vacía", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblMensaje.Text = $"ADVERTENCIA: {ex.Message}";
                MostrarEstadoCola();
            }
            catch (Exception ex)
            {
                // Captura errores generales (e.g., no se seleccionó el motivo)
                MessageBox.Show(ex.Message, "Error de Selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblMensaje.Text = $"ERROR: {ex.Message}";
            }
        }

        // =========================================================================
        // MOSTRAR ESTADO DE LA COLA
        // =========================================================================
        private void btnEstado_Click_1(object sender, EventArgs e)
        {
            MostrarEstadoCola();
        }

        private void MostrarEstadoCola()
        {
            lstCola.Items.Clear();
            lstHistorial.Items.Clear(); // Asumiendo que mantienes el lstHistorial

            int totalClientes = 0;

            // ===========================================
            // 1. Mostrar el estado de las COLAS POR MOTIVO
            // ===========================================
            foreach (var par in colasPorMotivo)
            {
                string motivo = par.Key;
                Queue<string> cola = par.Value;
                totalClientes += cola.Count;

                lstCola.Items.Add($"--- {motivo.ToUpper()} (Clientes: {cola.Count}) ---");

                if (cola.Count == 0)
                {
                    lstCola.Items.Add("   (Cola vacía)");
                }
                else
                {
                    string[] clientes = cola.ToArray();
                    for (int i = 0; i < clientes.Length; i++)
                    {
                        lstCola.Items.Add($"   [{i + 1}] {clientes[i]}");
                    }
                }
            }

            // ===========================================
            // 2. Mostrar el HISTORIAL (Se mantiene igual)
            // ===========================================
            if (historialAtendidos.Count == 0)
            {
                lstHistorial.Items.Add("--- HISTORIAL VACÍO ---");
            }
            else
            {
                foreach (string cliente in historialAtendidos)
                {
                    lstHistorial.Items.Add(cliente);
                }
            }

            // 3. Mensaje general de estado
            if (totalClientes == 0)
            {
                lblMensaje.Text = $"Todas las colas están vacías. Total de clientes atendidos: {historialAtendidos.Count}.";
            }
            else
            {
                lblMensaje.Text = $"Total de clientes en espera: {totalClientes} en diferentes colas.";
            }
        }

        // -------------------------------------------------------------------------
        // Métodos de Evento que pueden haber sido creados en el diseñador (dejados vacíos)
        // -------------------------------------------------------------------------


        private void lstCola_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbTipoSolictud_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstHistorial_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

