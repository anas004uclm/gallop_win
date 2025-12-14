using System;
using System.ComponentModel;

namespace gallop_win.models
{
    public class Jugador : INotifyPropertyChanged
    {
        private double _dinero = 1000;
        public double Dinero
        {
            get => _dinero;
            set
            {
                _dinero = value;
                OnPropertyChanged(nameof(Dinero));
            }
        }

        public string Nombre { get; set; } = "Jugador";
        public Caballo? CaballoApostado { get; set; }
        public double MontoApostado { get; set; }

        public bool HaApostado => CaballoApostado != null && MontoApostado > 0;

        public void Apostar(Caballo caballo, double monto)
        {
            if (monto <= 0 || monto > Dinero)
                throw new InvalidOperationException("Monto de apuesta inválido.");

            CaballoApostado = caballo;
            MontoApostado = monto;
            Dinero -= monto;
        }

        public void ProcesarResultado(Caballo caballoGanador)
        {
            if (!HaApostado) return;

            if (CaballoApostado == caballoGanador)
                Dinero += MontoApostado * 2; // gana el doble

            CaballoApostado = null;
            MontoApostado = 0;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string nombre)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
        }
    }
}

