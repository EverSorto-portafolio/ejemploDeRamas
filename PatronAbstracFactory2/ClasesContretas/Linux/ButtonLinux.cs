using System;
using System.Collections.Generic;
using System.Net.Quic;
using System.Text;
using PatronAbstracFactory2.Modelos;

namespace PatronAbstracFactory2.ClasesContretas.Linux
{
    internal class ButtonLinux : IButton
    {
        void IButton.Render()
        {
            Console.WriteLine("Se crea el boton en linux");
        }
    }
}
