using System;
using System.Collections.Generic;
using System.Text;

namespace EjemploDeBuilderModelo.Modelos
{
    public class CasaDelProletariado
    {
        // segunlos requerimientos de las clase anterior debo 
        // objeto Modelo 


        // la logica de negocios es la que me indica que y como debo de realizar 
        // las acciones que me generan algun valor 
        private IModelo _ImodeloCasa;

        // si un objeto no se declara no tiene valor en la memoria 
        // por lo que el recolector de basura lo limpiara

        // este modelo  lo vamos componer desde un elemento que sea 
        // implementado desde la interfaz. 


        public CasaDelProletariado(IModelo ImodeloCasa)
        {
            _ImodeloCasa = ImodeloCasa;
        }

        public void ConstruitCasa()
        {
            _ImodeloCasa.Puertas(6);
            _ImodeloCasa.Cuartos(7);
            _ImodeloCasa.Metroscuadrados(22);
        }
    }
}
