using gallop_win.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace gallop_win
{
    public partial class carrera : Window
    {
        private readonly Random random = new();
        private readonly List<Image> caballos = new();
        private bool carreraIniciada = false;
        private bool ganadorDeterminado = false;
        private readonly MediaPlayer sonidoCarrera = new();
        private const int DURACION_CARRERA_MS = 30000; // 30 segundos
        private DateTime inicioCarrera;
        // Orden real de llegada (1º, 2º, 3º...)
        private readonly Dictionary<Image, int> ordenLlegada = new();
        private int contadorLlegada = 0;



        //  Propiedades inmutables (recibidas del jugador)
        public Jugador JugadorActual { get; }
        public Caballo CaballoApostado { get; }

        //  Constructor correcto
        public carrera(Jugador jugador, Caballo caballo)
        {
            InitializeComponent();

            JugadorActual = jugador;
            CaballoApostado = caballo;

            caballos.AddRange(new[] { caballo1, caballo2, caballo3, caballo4, caballo5, caballo6, caballo7 });
            Loaded += Carrera_Loaded;
        }

        private async void Carrera_Loaded(object sender, RoutedEventArgs e)
        {
            PosicionarCaballos();
            await IniciarCuentaRegresiva();
            IniciarCarrera();
        }

        private void PosicionarCaballos()
        {
            double espacioVertical = carreraCanvas.ActualHeight / (caballos.Count + 1);

            for (int i = 0; i < caballos.Count; i++)
            {
                Canvas.SetLeft(caballos[i], 50);
                Canvas.SetTop(caballos[i], espacioVertical * (i + 1) - caballos[i].Height / 2);
            }
        }

        private async Task IniciarCuentaRegresiva()
        {
            TextBlock contador = new()
            {
                Text = "3",
                FontSize = 120,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Yellow,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            //  Lo añadimos al canvas ya existente
            carreraCanvas.Children.Add(contador);

            // Lo centramos en la ventana
            Canvas.SetLeft(contador, (carreraCanvas.ActualWidth / 2) - 40);
            Canvas.SetTop(contador, (carreraCanvas.ActualHeight / 2) - 60);

            for (int i = 3; i > 0; i--)
            {
                contador.Text = i.ToString();
                await Task.Delay(1000);
            }

            contador.Text = "¡YA!";
            await Task.Delay(800);

            // Eliminamos el contador y comenzamos la carrera
            carreraCanvas.Children.Remove(contador);
            IniciarCarrera();
        }


        private void IniciarCarrera()
        {
            if (carreraIniciada) return;
            carreraIniciada = true;

            // 🔊 Reproducir sonido de caballos en bucle mientras dure la carrera
            sonidoCarrera.Open(new Uri(System.IO.Path.GetFullPath("audios/carrera.mp3")));
            sonidoCarrera.Volume = 0.5;

            // Si el audio termina antes que la carrera, lo reiniciamos
            sonidoCarrera.MediaEnded += (s, e) =>
            {
                if (!ganadorDeterminado)
                {
                    sonidoCarrera.Position = TimeSpan.Zero;
                    sonidoCarrera.Play();
                }
            };

            sonidoCarrera.Play();

            // 🔹 Iniciar movimiento de todos los caballos
            foreach (var caballo in caballos)
                MoverCaballo(caballo);
        }



        private readonly Dictionary<Image, double> posicionesFinales = new();
        private int caballosTerminados = 0;
        private readonly object bloqueo = new();

        private async void MoverCaballo(Image caballo)
        {
            // Pequeño retraso inicial para que no salgan todos clavados
            await Task.Delay(random.Next(200, 800));

            double meta = carreraCanvas.ActualWidth - caballo.Width - 60;
            double posicionX = Canvas.GetLeft(caballo);
            double ultimaPos = posicionX;

            // Cada caballo tiene un ritmo distinto
            double ritmoBase = 0.8 + random.NextDouble() * 0.6;    // 0.8x a 1.4x
            double factorLocura = 0.7 + random.NextDouble() * 0.5; // 0.7 a 1.2

            while (posicionX < meta)
            {
                // Velocidad entre 4 y 8, modulada por el "carácter" del caballo
                double velocidad = random.Next(4, 9) * ritmoBase;
                velocidad *= (random.NextDouble() * factorLocura + 0.7);

                posicionX = Math.Min(meta, posicionX + velocidad);

                // Nunca retroceder visualmente
                if (posicionX > ultimaPos)
                {
                    Canvas.SetLeft(caballo, posicionX);
                    ultimaPos = posicionX;
                }

                await Task.Delay(random.Next(80, 140)); // ritmo de carrera
            }

            // Al terminar, lo dejamos EXACTAMENTE en la meta
            Canvas.SetLeft(caballo, meta);

            int orden;
            double posFinal;

            lock (bloqueo)
            {
                caballosTerminados++;

                // Guardamos posición final y orden de llegada real
                contadorLlegada++;
                ordenLlegada[caballo] = contadorLlegada;
                posicionesFinales[caballo] = Canvas.GetLeft(caballo);

                orden = contadorLlegada;
                posFinal = posicionesFinales[caballo];
            }

            // 🔎 Traza en "terminal" (Ventana de salida de Visual Studio)
            int idTag = -1;
            int.TryParse(caballo.Tag?.ToString(), out idTag);

            Console.WriteLine(
                $"[META] Caballo control={caballo.Name}, Id={idTag}, OrdenLlegada={orden}, X={posFinal}");

            // Solo el ÚLTIMO en llegar dispara el resultado
            bool soyUltimo = false;

            lock (bloqueo)
            {
                if (caballosTerminados == caballos.Count && !ganadorDeterminado)
                {
                    ganadorDeterminado = true;
                    soyUltimo = true;
                }
            }

            if (soyUltimo)
            {
                sonidoCarrera.Stop();
                MostrarResultados();
            }
        }



        private void MostrarResultados()
        {
            ganadorDeterminado = true; // seguridad extra

            // Construimos la clasificación usando la posición X y el Id guardado en Tag
            var clasificacion = posicionesFinales
                .OrderByDescending(kv => kv.Value)
                .Select((kv, i) => new
                {
                    Posicion = i + 1,
                    Image = kv.Key,
                    Id = int.TryParse(kv.Key.Tag?.ToString(), out int id) ? id : -1,
                    NombreControl = kv.Key.Name
                })
                .ToList();

            // Buscamos la posición del caballo apostado por Id real
            var resultado = clasificacion.FirstOrDefault(c => c.Id == CaballoApostado.Id);
            int posicionJugador = resultado?.Posicion ?? -1;

            double premio = 0;

            switch (posicionJugador)
            {
                case 1: premio = JugadorActual.MontoApostado * 4; break;
                case 2: premio = JugadorActual.MontoApostado * 2; break;
                case 3: premio = JugadorActual.MontoApostado * 1; break;
                default: premio = 0; break;
            }

            if (premio > 0)
                JugadorActual.Dinero += premio;

            // Texto de clasificación
            var sb = new StringBuilder();
            sb.AppendLine("🏁 Clasificación final:\n");

            foreach (var c in clasificacion)
            {
                // Nombre bonito: si es el apostado, usamos su Nombre real; si no, algo genérico
                string nombreCaballo = c.Id == CaballoApostado.Id
                    ? CaballoApostado.Nombre
                    : $"Caballo {c.Id}";

                sb.AppendLine($"{c.Posicion}º  -  {nombreCaballo}");
                // Si quieres ver también el control: sb.AppendLine($"{c.Posicion}º - {nombreCaballo} ({c.NombreControl})");
            }

            string mensajeFinal = premio > 0
                ? $" ¡Tu caballo {CaballoApostado.Nombre} quedó en el puesto {posicionJugador}!\nHas ganado {premio:C0}.\n\n{sb}\nTu nuevo saldo es {JugadorActual.Dinero:C0}."
                : $" Tu caballo {CaballoApostado.Nombre} no consiguió premio.\n\n{sb}\nTu nuevo saldo es {JugadorActual.Dinero:C0}.";

            MessageBox.Show(mensajeFinal, "Resultado de la carrera", MessageBoxButton.OK, MessageBoxImage.Information);

            // Volver a la pantalla de elección con el mismo jugador
            Application.Current.Dispatcher.Invoke(() =>
            {
                var ventanaEleccion = new Eleccion
                {
                    JugadorActual = this.JugadorActual
                };
                ventanaEleccion.Show();
                this.Close();
            });
        }





    }
}
