using System;
using System.Collections.Generic;
using System.Text;

namespace EjemploDeBuilderModelo.Modelos
{
    public  interface ICasCara
    {
        abstract ModeloCasa modeloCasa(); //metodoabstracto
        void Puertas(int puerta); // es la funcion de un set 
        void Cuartos(int Cuartos); // un set es el que envia informacion a modelo
        void Metroscuadrados(int MetrosCuadrados);
        void Picina(int MetrosCuadrados);
        void mirador(int Mirador);
        void plantas(int MetrosCuadrados);

    }
}
