using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PropertyChanged;

namespace Automoviles.MVVM.Models
{
    [AddINotifyPropertyChangedInterface]
    public class Automovil
    {
        public string Modelo { get; set; }
        public string Marca { get; set; }
        public string Descripcion { get; set; }
        public int Año { get; set; }
        public string Caracteristicas { get; set; }
        public string Imagen { get; set; }

    }
}
