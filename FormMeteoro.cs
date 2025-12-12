using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Meteoro
{
    public partial class FormMeteoro : Form
    {
        private GeoResult ciudad;
        private OpenMeteoClient client;
        private ForecastResponse? datosClima;
        private List<GeoResult> foundCities;

        public FormMeteoro()
        {
            InitializeComponent();

            client = new OpenMeteoClient();
            foundCities = new List<GeoResult>();

            // Ciudad por defecto: Madrid
            ciudad = new GeoResult
            {
                Latitude = 40.4168,
                Longitude = -3.7038
            };


            labelNombrePoblacion.Text = "Madrid";

            this.Load += FormMeteoro_Load;
        }
        #region Busqueda y carga de ciudad
        // Evento al cargar el formulario
        private async void FormMeteoro_Load(object? sender, EventArgs e)
        {
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;

            // Recuperar última ciudad buscada desde archivo
            string ultimaCiudad = File.Exists("ultimaCiudad.txt") ? File.ReadAllText("ultimaCiudad.txt") : "";

            if (!string.IsNullOrEmpty(ultimaCiudad))
            {
                try
                {
                    var lista = await client.GeocodeSearchAsync(ultimaCiudad);
                    if (lista != null && lista.Count > 0)
                    {
                        ciudad = lista[0];
                        labelNombrePoblacion.Text = ultimaCiudad;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo cargar la última ciudad: " + ex.Message);
                }
            }

            await CargarDatosAPI();
        }

        // Evento cambio pestaña
        private void TabControl_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ActualizarLabels(tabControl.SelectedIndex);
        }

        // Boton buscar ciudad
        private async void buttonBuscar_Click(object sender, EventArgs e)
        {
            string busqueda = textBoxBuscarPob.Text;
            if (string.IsNullOrWhiteSpace(busqueda))
            {
                MessageBox.Show("Por favor, escribe una ciudad.");
                return;
            }

            buttonBuscar.Enabled = false;
            buttonBuscar.Text = "Buscando...";

            try
            {
                foundCities = await client.GeocodeSearchAsync(busqueda) ?? new List<GeoResult>();
                comboBoxCargarPob.Items.Clear();

                if (foundCities.Count == 0)
                {
                    MessageBox.Show("No se encontraron ciudades.");
                    comboBoxCargarPob.Enabled = false;
                }
                else
                {
                    foreach (var city in foundCities)
                        comboBoxCargarPob.Items.Add(city.DisplayName);

                    comboBoxCargarPob.Enabled = true;
                    comboBoxCargarPob.SelectedIndex = 0;

                    File.WriteAllText("ultimaCiudad.txt", busqueda);
                    labelNombrePoblacion.Text = busqueda;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
            finally
            {
                buttonBuscar.Enabled = true;
                buttonBuscar.Text = "Buscar";
            }
        }

        // Boton cargar ciudad seleccionada
        private async void buttonCargar_Click(object sender, EventArgs e)
        {
            if (comboBoxCargarPob.SelectedIndex < 0 || comboBoxCargarPob.SelectedIndex >= foundCities.Count)
            {
                MessageBox.Show("Selecciona una ciudad de la lista primero.");
                return;
            }

            ciudad = foundCities[comboBoxCargarPob.SelectedIndex];
            labelNombrePoblacion.Text = ciudad.DisplayName;

            await CargarDatosAPI();
        }

        #endregion

        #region cargarDatos
        // Cargar datos desde la API
        private async Task CargarDatosAPI()
        {
            try
            {
                datosClima = await client.GetForecastAsync(ciudad.Latitude, ciudad.Longitude);
                if (datosClima?.Daily == null) return;

                var dailyData = datosClima.Daily;
                int dias = Math.Min(7, dailyData.Time.Count);

                // Actualizar nombres de pestañas con fechas
                for (int i = 0; i < dias; i++)
                    tabControl.TabPages[i].Text = dailyData.Time[i].ToString("ddd dd").ToUpper();

                ActualizarLabels(tabControl.SelectedIndex);
                CargarGraficasTemperaturas(datosClima);
                ActualizarTabDatos(datosClima);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        // Cargar gráficas de temperaturas
        private void CargarGraficasTemperaturas(ForecastResponse datos)
        {
            if (datos?.Daily == null || datos.Daily.Time == null) return;

            var daily = datos.Daily;
            int dias = Math.Min(7, daily.Time.Count);

            // Limpiar cualquier configuración previa
            chartTemp.Series.Clear();
            chartTemp.ChartAreas.Clear();
            chartTemp.Legends.Clear();

            // Configuración del área de la gráfica
            var area = new ChartArea("AreaTemp");
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LabelStyle.Angle = -45;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8f);
            chartTemp.ChartAreas.Add(area);

            // Leyenda en la parte superior
            var leyenda = new Legend("Default")
            {
                Docking = Docking.Top,
                Font = new Font("Segoe UI", 8f)
            };
            chartTemp.Legends.Add(leyenda);

            // Serie de temperaturas máximas
            var serieMax = new Series("Temp Max")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.Red,
                IsValueShownAsLabel = true,
                IsXValueIndexed = true,
                Legend = "Default"
            };
            serieMax["PointWidth"] = "0.4";

            // Serie de temperaturas mínimas
            var serieMin = new Series("Temp Min")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.Blue,
                IsValueShownAsLabel = true,
                IsXValueIndexed = true,
                Legend = "Default"
            };
            serieMin["PointWidth"] = "0.4";

            // Cargar los valores en ambas series
            for (int i = 0; i < dias; i++)
            {
                string etiqueta = daily.Time[i].ToString("ddd dd");
                serieMax.Points.AddXY(etiqueta, daily.TemperatureMax?[i] ?? 0);
                serieMin.Points.AddXY(etiqueta, daily.TemperatureMin?[i] ?? 0);
            }

            // Añadir las series al gráfico
            chartTemp.Series.Add(serieMax);
            chartTemp.Series.Add(serieMin);
        }

        #endregion

        #region Actualizaciones
        // Actualizar labels con datos del día escogido
        private void ActualizarLabels(int index)
        {
            if (datosClima?.Daily == null) return;

            var daily = datosClima.Daily;
            if (index < 0 || index >= daily.Time.Count) index = 0;

            double max = daily.TemperatureMax?[index] ?? 0;
            double min = daily.TemperatureMin?[index] ?? 0;
            double viento = daily.Windspeed10mMax?[index] ?? 0;
            int codigoClima = daily.Weathercode?[index] ?? 0;

            labelMostrarTempMax.Text = $"{max} °C";
            labelMostrarTempMin.Text = $"{min} °C";
            labelMostrarViento.Text = $"{viento} km/h";
            labelMostrarFecha.Text = daily.Time[index].ToShortDateString();
            labelMostrarAmpTerm.Text = $"{max - min} °C";

            labelMostrarClima.Text = ObtenerDescripcionClima(codigoClima);
            ActualizarImagen(codigoClima);
        }

        // Acutualiza la imagen segun el clima que hay
        private void ActualizarImagen(int code)
        {
            string rutaBaseImagenes = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Images");
            try
            {
                string archivo = code switch
                {
                    0 => "soleado.jpeg",
                    >= 1 and <= 3 => "nublado.jpeg",
                    >= 45 and <= 48 => "niebla.jpeg",
                    >= 51 and <= 67 or >= 80 and <= 82 => "lluvia.jpeg",
                    >= 71 and <= 77 => "nieve.jpeg",
                    >= 95 => "tormenta.jpeg",
                    _ => "desconocido.jpeg"
                };

                string ruta = Path.Combine(rutaBaseImagenes, archivo);
                if (File.Exists(ruta))
                {
                    using var img = Image.FromFile(ruta);
                    pictureBoxClima.Image = new Bitmap(img);
                }
                else
                {
                    pictureBoxClima.Image = null;
                }
            }
            catch
            {
                pictureBoxClima.Image = null;
            }
        }
        #endregion Actualizaciones

        #region Descripciones y Tabs
        // Descripción del clima según el código
        private string ObtenerDescripcionClima(int code)
        {
            return code switch
            {
                0 => "Cielo despejado",
                1 => "Mayormente despejado",
                2 => "Parcialmente nublado",
                3 => "Nublado",
                45 => "Niebla",
                48 => "Niebla con escarcha",
                51 => "Llovizna ligera",
                53 => "Llovizna moderada",
                55 => "Llovizna densa",
                61 => "Lluvia ligera",
                63 => "Lluvia moderada",
                65 => "Lluvia fuerte",
                71 => "Nevada ligera",
                73 => "Nevada moderada",
                75 => "Nevada fuerte",
                95 => "Tormenta eléctrica",
                96 or 99 => "Tormenta con granizo",
                _ => "Clima variable"
            };
        }

        // Datos del tab
        private void ActualizarTabDatos(ForecastResponse datos)
        {
            if (datos?.Daily == null || datos.Daily.Time == null) return;

            var daily = datos.Daily;
            int dias = Math.Min(tabControl.TabPages.Count, daily.Time.Count);

            for (int i = 0; i < dias; i++)
            {
                var page = tabControl.TabPages[i];
                page.Controls.Clear();

                var textBoxDatosAdicionales = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    Dock = DockStyle.Fill,
                    ScrollBars = ScrollBars.Vertical
                };

                // Coordenadas de la ciudad
                string coordenadas = $"Coordenadas de la ciudad:\r\n" +
                                     $"Latitud: {datos.Latitude}\r\n" +
                                     $"Longitud: {datos.Longitude}\r\n\r\n";

                // Datos adicionales del día
                string datosAdicionales = GenerarDatosTab(datos, i);

                textBoxDatosAdicionales.Text = coordenadas + datosAdicionales;
                page.Controls.Add(textBoxDatosAdicionales);
            }
        }

        // Genera el texto con información adicional de un día concreto
        private string GenerarDatosTab(ForecastResponse datos, int index)
        {
            var daily = datos.Daily;

            string descripcion = $"Datos adicionales para el día {daily.Time[index]:dddd, dd MMMM yyyy}:\n";
            descripcion += $"- Temperatura promedio: {CalcularTemperaturaPromedio(datos, index)} °C\n";

            return descripcion;
        }

        // Calcula la temperatura promedio entre máxima y mínima
        private double CalcularTemperaturaPromedio(ForecastResponse datos, int index)
        {
            var d = datos.Daily;
            double tempMax = d.TemperatureMax != null && index < d.TemperatureMax.Count ? (d.TemperatureMax[index] ?? 0) : 0;
            double tempMin = d.TemperatureMin != null && index < d.TemperatureMin.Count ? (d.TemperatureMin[index] ?? 0) : 0;
            return (tempMax + tempMin) / 2.0;
        }
        #endregion Descripciones y Tabs
    }
}
