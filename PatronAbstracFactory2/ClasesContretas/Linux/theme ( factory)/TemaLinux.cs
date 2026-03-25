using System;
using System.Collections.Generic;
using System.Text;
using PatronAbstracFactory2.Modelos;

namespace PatronAbstracFactory2.ClasesContretas.Linux.theme
{
    public class TemaLinux : Ithema
    {
        public IButton CrearButton()
        {
            return new ButtonLinux();
        }

        public ItexBox CrearcuadroDeTexto()
        {
            return new TextboxLinux(); 
        }

        public IListaDesplegable CrearListaDesplegable()
        {
            return new ListaDesplegable();
        }
    }
}

// paso 1- crear las reglas de las familias ( la interfaz) 
// paso 2 - crear las implementaicones de la interfaz
// paso 3 - ordenar el flujo de creacion de los elementos ( factory) 

