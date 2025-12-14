using gallop_win.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml.Linq;
using System.IO;
using System.ComponentModel;
using System.Windows.Media.Media3D;


namespace gallop_win
{
    /// <summary>
    /// Lógica de interacción para eleccion.xaml
    /// </summary>
    public partial class Eleccion : Window
    {
        MediaPlayer musicaFondo = new MediaPlayer();
        public Jugador JugadorActual { get; set; } = new Jugador();

        public List<Caballo> Caballos { get; set; } = new();
        // Para notificar cambios visuales
        public event PropertyChangedEventHandler? PropertyChanged;

        private Caballo? _caballoSeleccionado;
        public Caballo? CaballoSeleccionado
        {
            get => _caballoSeleccionado;
            set
            {
                _caballoSeleccionado = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CaballoSeleccionado)));
            }
        }





        public Eleccion(Jugador? jugador = null)
        {
            InitializeComponent();
            JugadorActual = jugador ?? new Jugador();

            DataContext = this;  // 🔹 Importante para que el binding funcione

            CargarCaballosDesdeXML();
            musicaFondo.Open(new Uri("audios/inicio.mp3", UriKind.Relative));
            musicaFondo.Volume = 0.2;

            musicaFondo.MediaEnded += (s, e) =>
            {
                musicaFondo.Position = TimeSpan.Zero;
                musicaFondo.Play();
            };
            musicaFondo.Play();
        }
        protected override void OnClosed(EventArgs e)
        {
            musicaFondo.Stop();
            base.OnClosed(e);
        }



        private void CargarCaballosDesdeXML()
        {
            try
            {
                string rutaXML = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "caballos.xml");

                if (!File.Exists(rutaXML))
                {
                    return;
                }

                XDocument xml = XDocument.Load(rutaXML);

                var caballosTemp = xml.Descendants("Caballo")
                    .Select(c => new Caballo
                    {
                        Id = (int?)c.Element("Id") ?? -1,  
                        Nombre = (string?)c.Element("Nombre"),
                        Peso = (double?)c.Element("Peso") ?? -1,
                        Descripcion = (string?)c.Element("Descripcion"),
                        ImagenExposicion = (string?)c.Element("ImagenExposicion"),
                        ImagenCarrera = (string?)c.Element("ImagenCarrera")
                    })
                    
                    .Where(c =>
                        !string.IsNullOrWhiteSpace(c.Nombre) &&
                        c.Peso > 0 &&
                        !string.IsNullOrWhiteSpace(c.Descripcion) &&
                        !string.IsNullOrWhiteSpace(c.ImagenExposicion) &&
                        !string.IsNullOrWhiteSpace(c.ImagenCarrera))
                    .ToList();

                
                int maxId = caballosTemp.Any() ? caballosTemp.Max(c => c.Id) : 0;
                foreach (var caballo in caballosTemp)
                {
                    if (caballo.Id == -1)
                    {
                        maxId++;
                        caballo.Id = maxId;
                    }
                }

                Caballos = caballosTemp;

                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer el archivo XML: " + ex.Message);
            }
            ListaCaballos.ItemsSource = Caballos;

        }


        private void Image_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            
        }
        private void AyudaImage_Click(object sender, RoutedEventArgs e)
        {
            App.ReproducirSonidoBoton();
            var ventana = new Instrucciones("apuesta")
            {
                Owner = this
            };
            ventana.ShowDialog();
        }


        private void ComprarFichas_Click(object sender, RoutedEventArgs e)
        {
            App.ReproducirSonidoBoton();
            // Abrimos la tienda pasando el mismo jugador
            var ventanaTienda = new comprarFichas(JugadorActual)
            {
                Owner = this
            };

            // La mostramos como modal (bloquea hasta que se cierre)
            ventanaTienda.ShowDialog();

            // Al volver, refrescamos visualmente el saldo
            txtDinero.Text = $"{JugadorActual.Dinero:C0}";
        }


        private void Salir_Click(object sender, RoutedEventArgs e)
        {
            App.ReproducirSonidoBoton();
            this.Close();
        }


        private void ElegirCaballo_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button boton && boton.DataContext is Caballo caballoSeleccionado)
            {
                // Desmarcar todos
                foreach (var c in Caballos)
                    c.EsSeleccionado = false;

                // Marcar el elegido
                caballoSeleccionado.EsSeleccionado = true;

                // 🔹 Guardar el caballo seleccionado en la propiedad
                CaballoSeleccionado = caballoSeleccionado;

                MessageBox.Show($"🏇 Has elegido a {caballoSeleccionado.Nombre}.\n¡Parece listo para arrasar en la carrera!",
                                "Caballo seleccionado",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
            }
        }
        private void txtApuesta_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Solo permitir dígitos
            e.Handled = !char.IsDigit(e.Text, 0);
        }
        private void Apostar_Click(object sender, RoutedEventArgs e)
        {
            if (CaballoSeleccionado == null)
            {
                MessageBox.Show("Primero debes elegir un caballo antes de apostar.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(txtApuesta.Text, out double monto) || monto <= 0)
            {
                MessageBox.Show("Introduce una cantidad válida para apostar.",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                JugadorActual.Apostar(CaballoSeleccionado, monto);
                txtDinero.Text = $"{JugadorActual.Dinero:C0}";

                MessageBox.Show(
                    $"Has apostado {monto:C0} al caballo {CaballoSeleccionado.Nombre}. ¡Mucha suerte!",
                    "Apuesta registrada", MessageBoxButton.OK, MessageBoxImage.Information);

                // ✅ Abre la carrera pasando jugador y caballo apostado
                var ventanaCarrera = new carrera(JugadorActual, CaballoSeleccionado);
                ventanaCarrera.Show();
                this.Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Error de apuesta", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

    }
}
