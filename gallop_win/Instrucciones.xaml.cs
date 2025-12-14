using System.Windows;

namespace gallop_win
{
    public partial class Instrucciones : Window
    {
        public Instrucciones(string modo = "generales")
        {
            InitializeComponent();

            if (modo == "apuesta")
                CargarInstruccionesApuesta();
            else
                CargarInstruccionesGenerales();
        }

        private void CargarInstruccionesGenerales()
        {
            TituloText.Text = "INSTRUCCIONES GENERALES";

            ContenidoText.Text =
                "Bienvenido a Gallop Win.\n\n" +
                "1. Objetivo del juego\n" +
                "   Tu misión es elegir el caballo que creas que lo dará todo en la pista, " +
                "apostar fichas por él y ver cómo compite en una carrera llena de emoción.\n\n" +
                "2. Pantalla de inicio\n" +
                "   • Botón Jugar: te lleva a la pantalla de elección de caballo.\n" +
                "   • Botón Instrucciones: abre esta ventana con las reglas generales.\n" +
                "   • Botón Salir: cierra el juego.\n\n" +
                "3. Fichas y saldo\n" +
                "   • Tu dinero se muestra siempre en la parte superior de la pantalla de elección.\n" +
                "   • Si te quedas corto, puedes usar el botón de comprar fichas para recargar tu saldo.\n\n" +
                "4. Elección del caballo\n" +
                "   • Desplázate por la lista de caballos.\n" +
                "   • Cada caballo tiene nombre, descripción y peso.\n" +
                "   • Pulsa en 'Elegir' para marcar el caballo con el que quieres jugártela.\n\n" +
                "5. La carrera\n" +
                "   • Tras apostar, se inicia la carrera con un contador y sonido de caballos.\n" +
                "   • Cada caballo tiene un ritmo distinto: algunos salen fuertes, otros remontan al final.\n" +
                "   • Al terminar, se muestra la clasificación completa y el resultado de tu apuesta.\n\n" +
                "6. Premios\n" +
                "   • Si tu caballo queda 1º: cobras x4 lo apostado.\n" +
                "   • Si queda 2º: cobras x2.\n" +
                "   • Si queda 3º: recuperas tu apuesta.\n" +
                "   • En cualquier otra posición: pierdes lo apostado.\n\n" +
                "Disfruta de las carreras, gestiona bien tus fichas y, sobre todo, pásalo en grande viendo " +
                "cómo tus caballos favoritos luchan por cruzar la meta en primer lugar.";
        }

        private void CargarInstruccionesApuesta()
        {
            TituloText.Text = "CÓMO APOSTAR";

            ContenidoText.Text =
                "Guía rápida para apostar en Gallop Win:\n\n" +
                "1. Revisa tu saldo\n" +
                "   • En la parte superior de la pantalla de elección verás tu dinero actual.\n" +
                "   • Si necesitas más, pulsa en el icono de comprar fichas y elige un paquete.\n\n" +
                "2. Elige tu caballo\n" +
                "   • Desplázate por la lista de caballos usando el scroll.\n" +
                "   • Fíjate en su nombre, descripción y peso.\n" +
                "   • Pulsa el botón 'Elegir' del caballo que te convenza.\n" +
                "   • Verás un mensaje de confirmación cuando hayas seleccionado correctamente.\n\n" +
                "3. Introduce la apuesta\n" +
                "   • En el cuadro de texto 'Apuesta' escribe la cantidad de dinero que quieras jugar.\n" +
                "   • Solo se permiten números positivos y no puedes apostar más de tu saldo actual.\n\n" +
                "4. Confirmar la apuesta\n" +
                "   • Pulsa el botón 'Apostar'.\n" +
                "   • Si falta algún dato o la cantidad no es válida, se mostrará un mensaje de aviso.\n" +
                "   • Si todo está correcto, tu apuesta se registra y se abrirá la pantalla de carrera.\n\n" +
                "5. Resultado de la carrera\n" +
                "   • Cuando la carrera termina, verás la clasificación completa de todos los caballos.\n" +
                "   • Según la posición de tu caballo se aplica el multiplicador:\n" +
                "       - 1º puesto: x4 lo apostado.\n" +
                "       - 2º puesto: x2.\n" +
                "       - 3º puesto: x1 (recuperas la apuesta).\n" +
                "   • Tu saldo se actualiza automáticamente para futuras apuestas.\n\n" +
                "Consejo: combina la información de cada caballo con un poco de intuición. " +
                "A veces el favorito no es el que cruza primero la meta.";
        }


        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

