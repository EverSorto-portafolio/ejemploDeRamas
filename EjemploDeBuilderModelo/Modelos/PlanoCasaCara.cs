using System;
using System.Collections.Generic;
using System.Text;

namespace EjemploDeBuilderModelo.Modelos
{
    public class PlanoCasaCara : ICasCara
    {
        private ModeloCasa _modelocasa = new ModeloCasa();

        public void Cuartos(int Cuartos)
        {
           _modelocasa.NumeroCuartos = Cuartos;
        }

        public void Metroscuadrados(int MetrosCuadrados)
        {
            _modelocasa.Metrocuadrados = MetrosCuadrados;
        }

        public void mirador(int Mirador)
        {
            _modelocasa.Mirador = Mirador;
        }

        public ModeloCasa modeloCasa()
        {
          return _modelocasa;
        }

        public void Picina(int picina)
        {
            _modelocasa.piscina =picina;


        }

        public void plantas(int plantas)
        {
            _modelocasa.Plantas = plantas;
        }

        public void Puertas(int puertas)
        {
            _modelocasa.Puertas = puertas;
        }
    }
}
