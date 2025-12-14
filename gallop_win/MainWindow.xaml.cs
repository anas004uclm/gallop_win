using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace gallop_win;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    MediaPlayer musicaFondo = new MediaPlayer();
    public MainWindow()
    {
        InitializeComponent();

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
    private void SalirButton_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void JugarButton_Click(object sender, RoutedEventArgs e)
    {
        var ventanaEleccion = new Eleccion();
        ventanaEleccion.Show();
        this.Close(); 
    }

    private void BotonInstrucciones_Click(object sender, RoutedEventArgs e)
    {
        var ventana = new Instrucciones("generales")
        {
            Owner = this
        };
        ventana.ShowDialog();
    }




}