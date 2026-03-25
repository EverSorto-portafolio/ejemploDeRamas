using System;
using System.Collections.Generic;
using System.Text;
using PatronAbstracFactory2.Modelos;

namespace PatronAbstracFactory2.ClasesContretas.windows
{
    public class ListaDesplegableWindows : IListaDesplegable
    {
        public void Remder()
        {
            Console.WriteLine("Lista Desplegable desde W10");
        }
    }
}
