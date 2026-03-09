using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace PracticaRA4.model
{
    public  class Serie :INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private string titulo;
        public string Titulo { get => titulo; set { titulo = value; OnPropertyChanged(); } }

        private string genero;
        public string Genero { get => genero; set { genero = value; OnPropertyChanged(); } }

        private bool vista;
        public bool Vista { get => vista; set { vista = value; OnPropertyChanged(); } }
    }
    
 
}
