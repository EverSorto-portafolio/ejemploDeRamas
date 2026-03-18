using System;
using System.Collections.Generic;
using System.Text;

namespace EjemploDeBuilderModelo.Modelos
{
    public  interface IModelo
    {
        // visal estudio tiene lin limter que es 
        // intelly idea 

        // las iterfaces on los contratos que se
        // suben para poder ejecutar las calses y
        // sustituit el new por la implementacion

        abstract ModeloCasa modeloCasa(); //metodoabstracto
        void Puertas(int puerta); // es la funcion de un set 
        void Cuartos(int Cuartos); // un set es el que envia informacion a modelo
        void Metroscuadrados(int MetrosCuadrados);
    }
}
