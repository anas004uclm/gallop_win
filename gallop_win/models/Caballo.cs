using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gallop_win.models
{
    public class Caballo
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = String.Empty;
        public double Peso { get; set; }
        public string Descripcion { get; set; } = String.Empty;
        public string ImagenExposicion { get; set; } = String.Empty;
        public string ImagenCarrera { get; set; } = String.Empty;
        private bool _esSeleccionado;
        public bool EsSeleccionado
        {
            get => _esSeleccionado;
            set
            {
                if (_esSeleccionado != value)
                {
                    _esSeleccionado = value;
                    OnPropertyChanged(nameof(EsSeleccionado));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }


    }

