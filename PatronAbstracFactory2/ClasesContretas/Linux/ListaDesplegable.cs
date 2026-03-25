using System;
using System.Collections.Generic;
using System.Text;
using PatronAbstracFactory2.Modelos;

namespace PatronAbstracFactory2.ClasesContretas.Linux
{
    public class ListaDesplegable : IListaDesplegable
    {
        public void Remder()
        {
            Console.WriteLine(" Renderizar lista \n " +
                "Lista desplegable");
        }
    }
}// creamos la iterfaz -> cada item
// creamos una interfaz -|> unir cada item
// Creando las calses que le van a dar logica 
// a esta metodo.
