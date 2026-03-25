using System;
using System.Collections.Generic;
using System.Text;
using PatronAbstracFactory2.Modelos;

namespace PatronAbstracFactory2.ClasesContretas.Linux
{
    public class TextboxLinux : ItexBox
    {
        public void Render()
        {
            Console.WriteLine("Se ha renderizado un textbox en linux");
        }
    }
}
