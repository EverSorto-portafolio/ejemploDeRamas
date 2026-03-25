using System;
using System.Collections.Generic;
using System.Text;

namespace PatronAbstracFactory2.Modelos
{
    public  interface Ithema
    {
         IListaDesplegable CrearListaDesplegable ();
         ItexBox CrearcuadroDeTexto();
        IButton CrearButton();


    }
}
