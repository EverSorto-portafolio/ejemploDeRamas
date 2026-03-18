using System;
using System.Collections.Generic;
using System.Text;

namespace EjemploDeBuilderModelo.Modelos
{
    public class Plano : IModelo
    {
        private ModeloCasa _modeloCasa = new(); // abstraccion 

        public void Cuartos(int Cuartos)
        {
            // ser como un set por que se va comunicar con el 
            // modelo y dentro del objeto va a modificar las 
            // propiedades 
            _modeloCasa.NumeroCuartos = Cuartos; // setter
        }

        public void Metroscuadrados(int MetrosCuadrados)
        {
           _modeloCasa.Metrocuadrados = MetrosCuadrados; // setter 
        }

        public ModeloCasa modeloCasa()  // get
        {
            return _modeloCasa;
            // con los demas metodos estamos creando la funcion del constructor 
            // le estamos dado los valores a las propiedades de la clase.
        }

        public void Puertas(int puerta)
        {
            _modeloCasa.Puertas = puerta;
        }

        // definri bajo los requerimientos que tengamos definidos 
        // dento de el modelo 
        // este modelo va a utilizar los componentes de la funcion 
        // a esta parte le podemo llamar builder.

        // inyectarlo -> es pasarlo por el constructor ( app.cs  build) -> .net para la web 
        // declararlo ->  new()
        // <T>MOoelo -> generic
    }
}
