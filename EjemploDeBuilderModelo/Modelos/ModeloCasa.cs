using System;
using System.Collections.Generic;
using System.Text;

namespace EjemploDeBuilderModelo.Modelos
{
    public  class ModeloCasa
    {
        public int Puertas { get; set; }
        public int NumeroCuartos { get; set; }
        public int Metrocuadrados { get; set; }
        public int piscina { get; set; }
        public int Plantas { get; set; }
        public int Mirador { get; set; }
        public void Mostrar()
        {
            Console.WriteLine($" La casa tiene {Puertas} puertas \n" +
                $"La casa tiene {NumeroCuartos} numero de cuartos \n" +
                $"en un espacio de {Metrocuadrados} metros cuadrados \n" +
                $"Plantas {Plantas} \n " +
                $"picina {piscina} \n " +
                $"mirador {Mirador} metros cuadrados");
        }
    }
}
