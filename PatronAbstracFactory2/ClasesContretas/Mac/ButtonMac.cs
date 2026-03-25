using System;
using System.Collections.Generic;
using System.Text;
using PatronAbstracFactory2.Modelos;

namespace PatronAbstracFactory2.ClasesContretas.Mac
{
    internal class ButtonMac : IButton
    {
        public void Render()
        {
            Console.
                WriteLine
                ("Se crea el boton para Mac");
        }
    }
}
