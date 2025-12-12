namespace Meteoro
{
    partial class FormMeteoro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }



        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMeteoro));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            textBoxBuscarPob = new TextBox();
            comboBoxCargarPob = new ComboBox();
            buttonBuscar = new Button();
            buttonCargar = new Button();
            tabControl = new TabControl();
            tabPageLunes = new TabPage();
            tabPageMartes = new TabPage();
            tabPageMiercoles = new TabPage();
            tabPageJueves = new TabPage();
            tabPageViernes = new TabPage();
            tabPageSabado = new TabPage();
            tabPageDomingo = new TabPage();
            pictureBoxClima = new PictureBox();
            groupBox1 = new GroupBox();
            labelTempMax = new Label();
            labelMostrarAmpTerm = new Label();
            labelMostrarFecha = new Label();
            labelMostrarClima = new Label();
            labelMostrarViento = new Label();
            labelMostrarTempMax = new Label();
            labelMostrarTempMin = new Label();
            labelAmpTerm = new Label();
            labelFecha = new Label();
            labelClima = new Label();
            labelViento = new Label();
            labelTempMin = new Label();
            labelNombrePoblacion = new Label();
            chartTemp = new System.Windows.Forms.DataVisualization.Charting.Chart();
            tabControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxClima).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartTemp).BeginInit();
            SuspendLayout();
            // 
            // textBoxBuscarPob
            // 
            textBoxBuscarPob.Location = new Point(256, 44);
            textBoxBuscarPob.Name = "textBoxBuscarPob";
            textBoxBuscarPob.Size = new Size(342, 27);
            textBoxBuscarPob.TabIndex = 0;
            // 
            // comboBoxCargarPob
            // 
            comboBoxCargarPob.FormattingEnabled = true;
            comboBoxCargarPob.Location = new Point(256, 77);
            comboBoxCargarPob.Name = "comboBoxCargarPob";
            comboBoxCargarPob.Size = new Size(342, 28);
            comboBoxCargarPob.TabIndex = 1;
            // 
            // buttonBuscar
            // 
            buttonBuscar.Location = new Point(599, 44);
            buttonBuscar.Name = "buttonBuscar";
            buttonBuscar.Size = new Size(104, 27);
            buttonBuscar.TabIndex = 1;
            buttonBuscar.Text = "Buscar";
            buttonBuscar.UseVisualStyleBackColor = true;
            buttonBuscar.Click += buttonBuscar_Click;
            // 
            // buttonCargar
            // 
            buttonCargar.Location = new Point(599, 77);
            buttonCargar.Name = "buttonCargar";
            buttonCargar.Size = new Size(102, 28);
            buttonCargar.TabIndex = 2;
            buttonCargar.Text = "Cargar";
            buttonCargar.UseVisualStyleBackColor = true;
            buttonCargar.Click += buttonCargar_Click;
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabPageLunes);
            tabControl.Controls.Add(tabPageMartes);
            tabControl.Controls.Add(tabPageMiercoles);
            tabControl.Controls.Add(tabPageJueves);
            tabControl.Controls.Add(tabPageViernes);
            tabControl.Controls.Add(tabPageSabado);
            tabControl.Controls.Add(tabPageDomingo);
            tabControl.Location = new Point(256, 107);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(447, 169);
            tabControl.TabIndex = 5;
            // 
            // tabPageLunes
            // 
            tabPageLunes.Location = new Point(4, 29);
            tabPageLunes.Name = "tabPageLunes";
            tabPageLunes.Padding = new Padding(3);
            tabPageLunes.Size = new Size(439, 136);
            tabPageLunes.TabIndex = 0;
            tabPageLunes.Text = "L";
            tabPageLunes.UseVisualStyleBackColor = true;
            // 
            // tabPageMartes
            // 
            tabPageMartes.Location = new Point(4, 29);
            tabPageMartes.Name = "tabPageMartes";
            tabPageMartes.Padding = new Padding(3);
            tabPageMartes.Size = new Size(439, 136);
            tabPageMartes.TabIndex = 1;
            tabPageMartes.Text = "M";
            tabPageMartes.UseVisualStyleBackColor = true;
            // 
            // tabPageMiercoles
            // 
            tabPageMiercoles.Location = new Point(4, 29);
            tabPageMiercoles.Name = "tabPageMiercoles";
            tabPageMiercoles.Padding = new Padding(3);
            tabPageMiercoles.Size = new Size(439, 136);
            tabPageMiercoles.TabIndex = 2;
            tabPageMiercoles.Text = "X";
            tabPageMiercoles.UseVisualStyleBackColor = true;
            // 
            // tabPageJueves
            // 
            tabPageJueves.Location = new Point(4, 29);
            tabPageJueves.Name = "tabPageJueves";
            tabPageJueves.Padding = new Padding(3);
            tabPageJueves.Size = new Size(439, 136);
            tabPageJueves.TabIndex = 3;
            tabPageJueves.Text = "J";
            tabPageJueves.UseVisualStyleBackColor = true;
            // 
            // tabPageViernes
            // 
            tabPageViernes.Location = new Point(4, 29);
            tabPageViernes.Name = "tabPageViernes";
            tabPageViernes.Padding = new Padding(3);
            tabPageViernes.Size = new Size(439, 136);
            tabPageViernes.TabIndex = 4;
            tabPageViernes.Text = "V";
            tabPageViernes.UseVisualStyleBackColor = true;
            // 
            // tabPageSabado
            // 
            tabPageSabado.Location = new Point(4, 29);
            tabPageSabado.Name = "tabPageSabado";
            tabPageSabado.Padding = new Padding(3);
            tabPageSabado.Size = new Size(439, 136);
            tabPageSabado.TabIndex = 5;
            tabPageSabado.Text = "S";
            tabPageSabado.UseVisualStyleBackColor = true;
            // 
            // tabPageDomingo
            // 
            tabPageDomingo.Location = new Point(4, 29);
            tabPageDomingo.Name = "tabPageDomingo";
            tabPageDomingo.Padding = new Padding(3);
            tabPageDomingo.Size = new Size(439, 136);
            tabPageDomingo.TabIndex = 6;
            tabPageDomingo.Text = "D";
            tabPageDomingo.UseVisualStyleBackColor = true;
            // 
            // pictureBoxClima
            // 
            pictureBoxClima.BackgroundImage = (Image)resources.GetObject("pictureBoxClima.BackgroundImage");
            pictureBoxClima.Image = (Image)resources.GetObject("pictureBoxClima.Image");
            pictureBoxClima.Location = new Point(-7, 40);
            pictureBoxClima.Name = "pictureBoxClima";
            pictureBoxClima.Size = new Size(261, 235);
            pictureBoxClima.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxClima.TabIndex = 6;
            pictureBoxClima.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(labelTempMax);
            groupBox1.Controls.Add(labelMostrarAmpTerm);
            groupBox1.Controls.Add(labelMostrarFecha);
            groupBox1.Controls.Add(labelMostrarClima);
            groupBox1.Controls.Add(labelMostrarViento);
            groupBox1.Controls.Add(labelMostrarTempMax);
            groupBox1.Controls.Add(labelMostrarTempMin);
            groupBox1.Controls.Add(labelAmpTerm);
            groupBox1.Controls.Add(labelFecha);
            groupBox1.Controls.Add(labelClima);
            groupBox1.Controls.Add(labelViento);
            groupBox1.Controls.Add(labelTempMin);
            groupBox1.Location = new Point(355, 273);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(348, 226);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos:";
            // 
            // labelTempMax
            // 
            labelTempMax.AutoSize = true;
            labelTempMax.Location = new Point(10, 53);
            labelTempMax.Name = "labelTempMax";
            labelTempMax.Size = new Size(166, 20);
            labelTempMax.TabIndex = 9;
            labelTempMax.Text = "☼Temperatura Máxima:";
            // 
            // labelMostrarAmpTerm
            // 
            labelMostrarAmpTerm.Anchor = AnchorStyles.None;
            labelMostrarAmpTerm.AutoSize = true;
            labelMostrarAmpTerm.Font = new Font("Segoe UI", 9F);
            labelMostrarAmpTerm.Location = new Point(188, 127);
            labelMostrarAmpTerm.Name = "labelMostrarAmpTerm";
            labelMostrarAmpTerm.Size = new Size(158, 20);
            labelMostrarAmpTerm.TabIndex = 13;
            labelMostrarAmpTerm.Text = "labelMostrarAmpTerm";
            // 
            // labelMostrarFecha
            // 
            labelMostrarFecha.Anchor = AnchorStyles.None;
            labelMostrarFecha.AutoSize = true;
            labelMostrarFecha.Font = new Font("Segoe UI", 9F);
            labelMostrarFecha.Location = new Point(188, 196);
            labelMostrarFecha.Name = "labelMostrarFecha";
            labelMostrarFecha.Size = new Size(131, 20);
            labelMostrarFecha.TabIndex = 12;
            labelMostrarFecha.Text = "labelMostrarFecha";
            // 
            // labelMostrarClima
            // 
            labelMostrarClima.Anchor = AnchorStyles.None;
            labelMostrarClima.AutoSize = true;
            labelMostrarClima.Font = new Font("Segoe UI", 9F);
            labelMostrarClima.Location = new Point(188, 160);
            labelMostrarClima.Name = "labelMostrarClima";
            labelMostrarClima.Size = new Size(131, 20);
            labelMostrarClima.TabIndex = 10;
            labelMostrarClima.Text = "labelMostrarClima";
            // 
            // labelMostrarViento
            // 
            labelMostrarViento.AutoSize = true;
            labelMostrarViento.Location = new Point(183, 89);
            labelMostrarViento.Name = "labelMostrarViento";
            labelMostrarViento.Size = new Size(136, 20);
            labelMostrarViento.TabIndex = 11;
            labelMostrarViento.Text = "labelMostrarViento";
            // 
            // labelMostrarTempMax
            // 
            labelMostrarTempMax.AutoSize = true;
            labelMostrarTempMax.Location = new Point(185, 53);
            labelMostrarTempMax.Name = "labelMostrarTempMax";
            labelMostrarTempMax.Size = new Size(158, 20);
            labelMostrarTempMax.TabIndex = 10;
            labelMostrarTempMax.Text = "labelMostrarTempMax";
            // 
            // labelMostrarTempMin
            // 
            labelMostrarTempMin.AutoSize = true;
            labelMostrarTempMin.Location = new Point(183, 23);
            labelMostrarTempMin.Name = "labelMostrarTempMin";
            labelMostrarTempMin.Size = new Size(155, 20);
            labelMostrarTempMin.TabIndex = 9;
            labelMostrarTempMin.Text = "labelMostrarTempMin";
            // 
            // labelAmpTerm
            // 
            labelAmpTerm.AutoSize = true;
            labelAmpTerm.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelAmpTerm.Location = new Point(10, 120);
            labelAmpTerm.Name = "labelAmpTerm";
            labelAmpTerm.Size = new Size(149, 20);
            labelAmpTerm.TabIndex = 5;
            labelAmpTerm.Text = "°C Amplitud Termica:";
            // 
            // labelFecha
            // 
            labelFecha.AutoSize = true;
            labelFecha.Location = new Point(10, 189);
            labelFecha.Name = "labelFecha";
            labelFecha.Size = new Size(119, 20);
            labelFecha.TabIndex = 4;
            labelFecha.Text = "📅Fecha y Hora:";
            // 
            // labelClima
            // 
            labelClima.AutoSize = true;
            labelClima.Location = new Point(10, 153);
            labelClima.Name = "labelClima";
            labelClima.Size = new Size(137, 20);
            labelClima.TabIndex = 3;
            labelClima.Text = "🌦️Clima Estimado:";
            // 
            // labelViento
            // 
            labelViento.AutoSize = true;
            labelViento.Location = new Point(10, 89);
            labelViento.Name = "labelViento";
            labelViento.Size = new Size(114, 20);
            labelViento.TabIndex = 2;
            labelViento.Text = "𓂃☁︎ 𓂃 Viento:";
            // 
            // labelTempMin
            // 
            labelTempMin.AutoSize = true;
            labelTempMin.Location = new Point(10, 23);
            labelTempMin.Name = "labelTempMin";
            labelTempMin.Size = new Size(171, 20);
            labelTempMin.TabIndex = 0;
            labelTempMin.Text = "❄️Temperatura Mínima:";
            // 
            // labelNombrePoblacion
            // 
            labelNombrePoblacion.AutoSize = true;
            labelNombrePoblacion.BackColor = SystemColors.ActiveCaption;
            labelNombrePoblacion.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelNombrePoblacion.Location = new Point(6, 13);
            labelNombrePoblacion.Name = "labelNombrePoblacion";
            labelNombrePoblacion.Size = new Size(248, 24);
            labelNombrePoblacion.TabIndex = 8;
            labelNombrePoblacion.Text = "labelNombrePoblacion";
            // 
            // chartTemp
            // 
            chartArea1.Name = "ChartArea1";
            chartTemp.ChartAreas.Add(chartArea1);
            legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend1.Name = "Legend1";
            chartTemp.Legends.Add(legend1);
            chartTemp.Location = new Point(-7, 273);
            chartTemp.Name = "chartTemp";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartTemp.Series.Add(series1);
            chartTemp.Size = new Size(366, 220);
            chartTemp.TabIndex = 9;
            chartTemp.Text = "Gráfica";
            // 
            // FormMeteoro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Menu;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(702, 493);
            Controls.Add(chartTemp);
            Controls.Add(labelNombrePoblacion);
            Controls.Add(groupBox1);
            Controls.Add(pictureBoxClima);
            Controls.Add(tabControl);
            Controls.Add(buttonCargar);
            Controls.Add(buttonBuscar);
            Controls.Add(comboBoxCargarPob);
            Controls.Add(textBoxBuscarPob);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormMeteoro";
            Text = "El Tiempo en...";
            tabControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxClima).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartTemp).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }


        private TextBox textBoxBuscarPob;
        private ComboBox comboBoxCargarPob;
        private Button buttonBuscar;
        private Button buttonCargar;
        private TabControl tabControl;
        private TabPage tabPageLunes;
        private TabPage tabPageMartes;
        private TabPage tabPageMiercoles;
        private TabPage tabPageJueves;
        private TabPage tabPageViernes;
        private TabPage tabPageSabado;
        private TabPage tabPageDomingo;
        private PictureBox pictureBoxClima;
        private GroupBox groupBox1;
        private Label labelTempMin;
        private Label labelAmpTerm;
        private Label labelFecha;
        private Label labelClima;
        private Label labelViento;
        private Label labelNombrePoblacion;
        private Label labelMostrarFecha;
        private Label labelMostrarClima;
        private Label labelMostrarViento;
        private Label labelMostrarTempMax;
        private Label labelMostrarTempMin;
        private Label labelMostrarAmpTerm;
        private Label labelTempMax;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTemp;
    }
}