using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace gallop_win;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private static MediaPlayer botonPlayer;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Cargamos el sonido del botón una vez
        botonPlayer = new MediaPlayer();
        botonPlayer.Open(new Uri(System.IO.Path.GetFullPath("audios/boton.mp3"), UriKind.Absolute));
        botonPlayer.Volume = 1.0;

        // 🔁 Registramos un handler global para TODOS los botones de la app
        EventManager.RegisterClassHandler(
            typeof(Button),
            Button.ClickEvent,
            new RoutedEventHandler(GlobalButtonClick));
    }

    private void GlobalButtonClick(object sender, RoutedEventArgs e)
    {
        ReproducirSonidoBoton();
    }

    // Método reutilizable para imágenes u otros controles clicables
    public static void ReproducirSonidoBoton()
    {
        if (botonPlayer == null)
            return;

        botonPlayer.Position = TimeSpan.Zero;
        botonPlayer.Play();
    }
}


