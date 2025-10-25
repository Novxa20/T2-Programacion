using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using G15_InventoryApp_Modern.Models;

namespace G15_InventoryApp_Modern
{
    public class MainForm : Form
    {
        // Controls with G15_ prefix
        private Panel G15_panelHeader;
        private Label G15_lblTitulo;
        private GroupBox G15_grpRegistro, G15_grpBusqueda, G15_grpCalculo;
        private TextBox G15_txtNombre, G15_txtPrecio, G15_txtCantidad, G15_txtBuscar;
        private ComboBox G15_cmbCategoria, G15_cmbCategoriaCalculo;
        private Button G15_btnRegistrar, G15_btnLimpiar, G15_btnBuscar, G15_btnMostrarTodos;
        private Button G15_btnOrdenarPrecio, G15_btnCalcularStock, G15_btnVerEstadisticas;
        private RadioButton G15_rdoAsc, G15_rdoDesc;
        private DataGridView G15_dgvProductos;
        private Label G15_lblTotalProductos, G15_lblStockResultado;

        // Data
        private List<Product> G15_productos = new List<Product>();
        private int G15_nextId = 1;

        public MainForm()
        {
            InitializeComponent();
            SeedSampleData();
            RefreshGrid();
        }

        private void InitializeComponent()
        {
            // Form
            this.Text = "Sistema de Gestión de Inventarios - Grupo G15";
            this.Size = new Size(1000, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

            // Header panel
            G15_panelHeader = new Panel() { Dock = DockStyle.Top, Height = 70, BackColor = Color.FromArgb(10, 90, 200) };
            G15_lblTitulo = new Label() { Text = "Sistema de Gestión de Inventarios - Grupo G15", ForeColor = Color.White, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill, Padding = new Padding(20, 0, 0, 0), Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            G15_panelHeader.Controls.Add(G15_lblTitulo);
            this.Controls.Add(G15_panelHeader);

            // Registro group - modern card style
            G15_grpRegistro = new GroupBox() { Text = "Registro de Productos", Left = 12, Top = 90, Width = 330, Height = 230, FlatStyle = FlatStyle.Flat };
            G15_grpRegistro.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.Controls.Add(G15_grpRegistro);

            var lblNombre = new Label() { Text = "Nombre del Producto", Left = 12, Top = 28, Width = 140 };
            G15_txtNombre = new TextBox() { Left = 12, Top = 48, Width = 300, Height = 26 };

            var lblCategoria = new Label() { Text = "Categoría", Left = 12, Top = 78, Width = 140 };
            G15_cmbCategoria = new ComboBox() { Left = 12, Top = 98, Width = 300, Height = 26, DropDownStyle = ComboBoxStyle.DropDownList };
            G15_cmbCategoria.Items.AddRange(new string[] { "Smartphones", "Laptops", "Tablets", "Auriculares", "Cámaras", "Televisores", "Accesorios" });
            G15_cmbCategoria.SelectedIndex = 0;

            var lblPrecio = new Label() { Text = "Precio (S/)", Left = 12, Top = 128, Width = 140 };
            G15_txtPrecio = new TextBox() { Left = 12, Top = 148, Width = 140, Height = 26 };

            var lblCantidad = new Label() { Text = "Cantidad", Left = 172, Top = 128, Width = 80 };
            G15_txtCantidad = new TextBox() { Left = 172, Top = 148, Width = 140, Height = 26 };

            G15_btnRegistrar = CreateButton("Registrar Producto", new Point(12, 182), Color.FromArgb(76, 175, 80));
            G15_btnRegistrar.Click += G15_btnRegistrar_Click;

            G15_btnLimpiar = CreateButton("Limpiar Campos", new Point(182, 182), Color.FromArgb(255, 152, 0));
            G15_btnLimpiar.Click += (s,e)=> ClearRegistroFields();

            G15_grpRegistro.Controls.AddRange(new Control[] { lblNombre, G15_txtNombre, lblCategoria, G15_cmbCategoria, lblPrecio, G15_txtPrecio, lblCantidad, G15_txtCantidad, G15_btnRegistrar, G15_btnLimpiar });

            // Busqueda group
            G15_grpBusqueda = new GroupBox() { Text = "Búsqueda de Productos", Left = 354, Top = 90, Width = 634, Height = 150 };
            this.Controls.Add(G15_grpBusqueda);

            var lblBuscar = new Label() { Text = "Buscar por nombre", Left = 12, Top = 28, Width = 140 };
            G15_txtBuscar = new TextBox() { Left = 12, Top = 48, Width = 360, Height = 26 };
            G15_btnBuscar = CreateButton("Buscar", new Point(380, 46), Color.FromArgb(10, 90, 200));
            G15_btnBuscar.Click += G15_btnBuscar_Click;

            G15_btnMostrarTodos = CreateButton("Mostrar Todos", new Point(470, 46), Color.FromArgb(123, 31, 162));
            G15_btnMostrarTodos.Click += (s,e)=> RefreshGrid();

            var lblOrden = new Label() { Text = "Ordenamiento por Precio", Left = 12, Top = 82, Width = 200 };
            G15_rdoAsc = new RadioButton() { Text = "Ascendente (Menor a Mayor)", Left = 12, Top = 102, Width = 220, Checked = true };
            G15_rdoDesc = new RadioButton() { Text = "Descendente (Mayor a Menor)", Left = 240, Top = 102, Width = 220 };

            G15_btnOrdenarPrecio = CreateButton("Ordenar por Precio", new Point(470, 96), Color.FromArgb(0, 120, 100));
            G15_btnOrdenarPrecio.Click += G15_btnOrdenarPrecio_Click;

            G15_grpBusqueda.Controls.AddRange(new Control[] { lblBuscar, G15_txtBuscar, G15_btnBuscar, G15_btnMostrarTodos, lblOrden, G15_rdoAsc, G15_rdoDesc, G15_btnOrdenarPrecio });

            // Calculo group
            G15_grpCalculo = new GroupBox() { Text = "Cálculo de Stock por Categoría (Recursivo)", Left = 354, Top = 250, Width = 634, Height = 120 };
            this.Controls.Add(G15_grpCalculo);

            var lblSelCat = new Label() { Text = "Seleccionar categoría", Left = 12, Top = 28, Width = 140 };
            G15_cmbCategoriaCalculo = new ComboBox() { Left = 12, Top = 48, Width = 360, Height = 26, DropDownStyle = ComboBoxStyle.DropDownList };
            G15_cmbCategoriaCalculo.Items.AddRange(new string[] { "Smartphones", "Laptops", "Tablets", "Auriculares", "Cámaras", "Televisores", "Accesorios" });
            G15_cmbCategoriaCalculo.SelectedIndex = 0;

            G15_btnCalcularStock = CreateButton("Calcular Stock Total (Recursivo)", new Point(380, 46), Color.FromArgb(0, 120, 100));
            G15_btnCalcularStock.Click += G15_btnCalcularStock_Click;

            G15_lblStockResultado = new Label() { Text = "Stock: No calculado", Left = 12, Top = 78, Width = 560 };

            G15_grpCalculo.Controls.AddRange(new Control[] { lblSelCat, G15_cmbCategoriaCalculo, G15_btnCalcularStock, G15_lblStockResultado });

            // DataGridView
            G15_dgvProductos = new DataGridView() { Left = 12, Top = 390, Width = 976, Height = 220, ReadOnly = true, AutoGenerateColumns = false, AllowUserToAddRows = false };
            G15_dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            G15_dgvProductos.EnableHeadersVisualStyles = false;
            G15_dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
            G15_dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            G15_dgvProductos.RowTemplate.Height = 28;
            G15_dgvProductos.BackgroundColor = Color.White;

            G15_dgvProductos.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "ID", DataPropertyName = "Id", Width=50 });
            G15_dgvProductos.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Nombre del Producto", DataPropertyName = "G15_nombre", Width=300 });
            G15_dgvProductos.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Categoría", DataPropertyName = "G15_categoria", Width=140 });
            G15_dgvProductos.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Precio (S/)", DataPropertyName = "G15_precio", Width=120 });
            G15_dgvProductos.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Stock", DataPropertyName = "G15_cantidad", Width=80 });
            G15_dgvProductos.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Valor Total", DataPropertyName = "G15_valorTotal", Width=140 });

            this.Controls.Add(G15_dgvProductos);

            G15_lblTotalProductos = new Label() { Text = "Total de productos: 0", Left = 12, Top = 620, Width = 300 };
            this.Controls.Add(G15_lblTotalProductos);

            G15_btnVerEstadisticas = CreateButton("Ver Estadísticas Generales", new Point(780, 620), Color.FromArgb(200, 35, 51));
            G15_btnVerEstadisticas.Click += G15_btnVerEstadisticas_Click;
            this.Controls.Add(G15_btnVerEstadisticas);
        }

        // Helper method to create flat modern buttons
        private Button CreateButton(string text, Point location, Color backColor)
        {
            var btn = new Button();
            btn.Text = text;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.Location = location;
            btn.Size = new Size(160, 32);
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void SeedSampleData()
        {
            AddProductInternal(new Product(){ G15_nombre="iPhone 15 Pro Max", G15_categoria="Smartphones", G15_precio=1299.99m, G15_cantidad=25});
            AddProductInternal(new Product(){ G15_nombre="Samsung Galaxy S24 Ultra", G15_categoria="Smartphones", G15_precio=1199.99m, G15_cantidad=20});
            AddProductInternal(new Product(){ G15_nombre="MacBook Pro M3 16\"", G15_categoria="Laptops", G15_precio=2499.99m, G15_cantidad=10});
            AddProductInternal(new Product(){ G15_nombre="Dell XPS 15", G15_categoria="Laptops", G15_precio=1899.99m, G15_cantidad=15});
            AddProductInternal(new Product(){ G15_nombre="iPad Pro 12.9\"", G15_categoria="Tablets", G15_precio=1099.99m, G15_cantidad=18});
            AddProductInternal(new Product(){ G15_nombre="Surface Pro 9", G15_categoria="Tablets", G15_precio=999.99m, G15_cantidad=12});
        }

        private void AddProductInternal(Product p)
        {
            p.Id = G15_nextId++;
            G15_productos.Add(p);
        }

        private void RefreshGrid(IEnumerable<Product> subset = null)
        {
            var list = (subset == null) ? G15_productos.ToList() : subset.ToList();
            G15_dgvProductos.DataSource = null;
            G15_dgvProductos.DataSource = list;
            G15_lblTotalProductos.Text = $"Total de productos: {list.Count}";
        }

        private void ClearRegistroFields()
        {
            G15_txtNombre.Text = "";
            G15_cmbCategoria.SelectedIndex = 0;
            G15_txtPrecio.Text = "";
            G15_txtCantidad.Text = "";
        }

        private void G15_btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = G15_txtNombre.Text.Trim();
                if (string.IsNullOrEmpty(nombre))
                    throw new ArgumentException("El nombre del producto es obligatorio.");

                string categoria = G15_cmbCategoria.SelectedItem?.ToString() ?? "";
                if (string.IsNullOrEmpty(categoria))
                    throw new ArgumentException("La categoría es obligatoria.");

                if (!decimal.TryParse(G15_txtPrecio.Text.Trim(), out decimal precio) || precio < 0)
                    throw new ArgumentException("El precio debe ser un número válido mayor o igual a 0.");

                if (!int.TryParse(G15_txtCantidad.Text.Trim(), out int cantidad) || cantidad < 0)
                    throw new ArgumentException("La cantidad debe ser un entero mayor o igual a 0.");

                if (G15_productos.Any(p => p.G15_nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException("Ya existe un producto con ese nombre.");

                var prod = new Product()
                {
                    Id = G15_nextId++,
                    G15_nombre = nombre,
                    G15_categoria = categoria,
                    G15_precio = precio,
                    G15_cantidad = cantidad
                };

                G15_productos.Add(prod);
                RefreshGrid();
                ClearRegistroFields();
                MessageBox.Show("Producto registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar producto:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void G15_btnBuscar_Click(object sender, EventArgs e)
        {
            string term = G15_txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(term))
            {
                MessageBox.Show("Ingrese un término de búsqueda.", "Buscar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var matches = G15_productos.Where(p => p.G15_nombre.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            RefreshGrid(matches);
        }

        private void G15_btnOrdenarPrecio_Click(object sender, EventArgs e)
        {
            List<Product> sorted;
            if (G15_rdoAsc.Checked)
                sorted = G15_productos.OrderBy(p => p.G15_precio).ToList();
            else
                sorted = G15_productos.OrderByDescending(p => p.G15_precio).ToList();

            RefreshGrid(sorted);
        }

        private int G15_CalcularStockRecursivo(string categoria, int index = 0)
        {
            if (index >= G15_productos.Count) return 0;
            int add = G15_productos[index].G15_categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase) ? G15_productos[index].G15_cantidad : 0;
            return add + G15_CalcularStockRecursivo(categoria, index + 1);
        }

        private void G15_btnCalcularStock_Click(object sender, EventArgs e)
        {
            string categoria = G15_cmbCategoriaCalculo.SelectedItem?.ToString() ?? "";
            if (string.IsNullOrEmpty(categoria))
            {
                MessageBox.Show("Seleccione una categoría.", "Calcular Stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int total = G15_CalcularStockRecursivo(categoria, 0);
            G15_lblStockResultado.Text = $"Stock de {categoria}: {total}";
        }

        private void G15_btnVerEstadisticas_Click(object sender, EventArgs e)
        {
            int totalProductos = G15_productos.Count;
            decimal valorInventario = G15_productos.Sum(p => p.G15_valorTotal);
            var byCategory = G15_productos.GroupBy(p => p.G15_categoria)
                .Select(g => new { Category = g.Key, Count = g.Count(), Stock = g.Sum(x => x.G15_cantidad) })
                .ToList();

            string msg = $"Total productos: {totalProductos}\nValor total inventario: S/ {valorInventario:N2}\n\nPor categoría:\n";
            foreach (var c in byCategory)
            {
                msg += $"- {c.Category}: {c.Count} artículos, Stock: {c.Stock}\n";
            }

            MessageBox.Show(msg, "Estadísticas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
