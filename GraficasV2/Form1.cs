using GraficasV2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GraficasV2
{
    public partial class Form1 : Form
    {
        private List<Videojuego> listaVideojuegos = new List<Videojuego>();
        private Chart chartBarras;
        private Chart chartPastel;
        private Chart chartLineas;

        public Form1()
        {
            InitializeComponent();
            ConfigurarFormulario();
            CrearGraficosPorCodigo();
            this.btnCargar.Click += new EventHandler(this.btnCargar_Click);
            this.cmbFiltroGenero.SelectedIndexChanged += new EventHandler(this.cmbFiltroGenero_SelectedIndexChanged);
        }

        private void ConfigurarFormulario()
        {
            this.Size = new Size(1450, 700);
            this.Text = "Dashboard de Ventas de Videojuegos";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void CrearGraficosPorCodigo()
        {
            chartBarras = new Chart();
            chartBarras.Size = new Size(320, 250);
            chartBarras.Location = new Point(700, 20);
            chartBarras.ChartAreas.Add(new ChartArea("AreaBarras"));
            chartBarras.Series.Add(new Series("Ventas"));
            chartBarras.Series["Ventas"].ChartType = SeriesChartType.Bar;
            this.Controls.Add(chartBarras);

            chartPastel = new Chart();
            chartPastel.Size = new Size(320, 250);
            chartPastel.Location = new Point(1050, 20);
            chartPastel.ChartAreas.Add(new ChartArea("AreaPastel"));
            chartPastel.Series.Add(new Series("Plataformas"));
            chartPastel.Series["Plataformas"].ChartType = SeriesChartType.Pie;
            this.Controls.Add(chartPastel);

            chartLineas = new Chart();
            chartLineas.Size = new Size(670, 250);
            chartLineas.Location = new Point(700, 280);
            chartLineas.ChartAreas.Add(new ChartArea("AreaLineas"));
            chartLineas.Series.Add(new Series("Evolucion"));
            chartLineas.Series["Evolucion"].ChartType = SeriesChartType.Line;
            chartLineas.Series["Evolucion"].BorderWidth = 3;
            chartLineas.Series["Evolucion"].Color = Color.DodgerBlue;
            this.Controls.Add(chartLineas);
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos CSV (*.csv)|*.csv";
            openFileDialog.Title = "Selecciona el dataset de Kaggle (vgsales.csv)";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                CargarDatosCSV(openFileDialog.FileName);
                LlenarFiltros();
                ActualizarDashboard("Todos");
            }
        }
        private void CargarDatosCSV(string rutaArchivo)
        {
            listaVideojuegos.Clear();
            string[] lineas = File.ReadAllLines(rutaArchivo);

            for (int i = 1; i < lineas.Length; i++)
            {
                try
                {
                    string[] columnas = lineas[i].Split(',');
                    if (columnas.Length >= 11)
                    {
                        Videojuego juego = new Videojuego
                        {
                            Nombre = columnas[1],
                            Plataforma = columnas[2],
                            Anio = int.TryParse(columnas[3], out int anio) ? anio : 0,
                            Genero = columnas[4],
                            Publisher = columnas[5],
                            VentasGlobales = double.TryParse(columnas[10].Replace(".", ","), out double ventas) ? ventas : 0
                        };
                        listaVideojuegos.Add(juego);
                    }
                }
                catch { }
            }
            MessageBox.Show($"¡Se cargaron {listaVideojuegos.Count} registros correctamente!", "Éxito");
        }

        private void LlenarFiltros()
        {
            cmbFiltroGenero.Items.Clear();
            cmbFiltroGenero.Items.Add("Todos");

            var generosUnicos = listaVideojuegos.Select(v => v.Genero).Distinct().Where(g => !string.IsNullOrEmpty(g)).ToList();
            foreach (var gen in generosUnicos)
            {
                cmbFiltroGenero.Items.Add(gen);
            }
            cmbFiltroGenero.SelectedIndex = 0;
        }

        private void cmbFiltroGenero_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFiltroGenero.SelectedItem != null)
            {
                string generoSeleccionado = cmbFiltroGenero.SelectedItem.ToString();
                ActualizarDashboard(generoSeleccionado);
            }
        }
        private void ActualizarDashboard(string generoFiltro)
        {
            var datosFiltrados = listaVideojuegos;
            if (generoFiltro != "Todos")
            {
                datosFiltrados = listaVideojuegos.Where(v => v.Genero == generoFiltro).ToList();
            }

            dgvDatos.DataSource = null;
            dgvDatos.DataSource = datosFiltrados;

            chartBarras.Series[0].Points.Clear();
            chartPastel.Series[0].Points.Clear();
            chartLineas.Series[0].Points.Clear();
            chartBarras.Titles.Clear();
            chartPastel.Titles.Clear();
            chartLineas.Titles.Clear();

            if (datosFiltrados.Count == 0) return;

            var top5 = datosFiltrados.OrderByDescending(v => v.VentasGlobales).Take(5).ToList();
            foreach (var juego in top5)
            {
                chartBarras.Series["Ventas"].Points.AddXY(juego.Nombre, juego.VentasGlobales);
            }
            chartBarras.Titles.Add("Top 5 Juegos Más Vendidos (Millones)");

            var ventasPlataforma = datosFiltrados
                .GroupBy(v => v.Plataforma)
                .Select(g => new { Plataforma = g.Key, Total = g.Sum(v => v.VentasGlobales) })
                .OrderByDescending(x => x.Total).Take(5).ToList();

            foreach (var item in ventasPlataforma)
            {
                chartPastel.Series["Plataformas"].Points.AddXY(item.Plataforma, item.Total);
            }
            chartPastel.Titles.Add("Ventas por Plataforma (Top 5)");


            var ventasAnio = datosFiltrados
                .Where(v => v.Anio > 1980 && v.Anio <= 2020) 
                .GroupBy(v => v.Anio)
                .Select(g => new { Anio = g.Key, Total = g.Sum(v => v.VentasGlobales) })
                .OrderBy(x => x.Anio).ToList();

            foreach (var item in ventasAnio)
            {
                chartLineas.Series["Evolucion"].Points.AddXY(item.Anio, item.Total);
            }
            chartLineas.Titles.Add("Evolución de Ventas por Año");
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
