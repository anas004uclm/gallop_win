using gallop_win.models;
using System;
using System.Windows;

namespace gallop_win
{
    /// <summary>
    /// Lógica de interacción para comprarFichas.xaml
    /// </summary>
    public partial class comprarFichas : Window
    {
        public Jugador JugadorActual { get; }

        public comprarFichas(Jugador jugador)
        {
            InitializeComponent();
            JugadorActual = jugador;
        }

        private void AñadirFichas(int cantidad, string nombrePack)
        {
            JugadorActual.Dinero += cantidad;

            

            // Cerramos la ventana de tienda tras la compra
            this.Close();
        }

        private void ComprarPackBronce_Click(object sender, RoutedEventArgs e)
        {
            // 500 fichas (ejemplo)
            AñadirFichas(500, "Pack Bronce");
        }

        private void ComprarPackPlata_Click(object sender, RoutedEventArgs e)
        {
            // 1200 fichas (ejemplo)
            AñadirFichas(1200, "Pack Plata");
        }

        private void ComprarPackOro_Click(object sender, RoutedEventArgs e)
        {
            // 3000 fichas (ejemplo)
            AñadirFichas(3000, "Pack Oro");
        }

        private void Volver_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

