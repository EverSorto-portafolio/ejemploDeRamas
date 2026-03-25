using System;
using System.Collections.Generic;
using System.Text;
using PatronAbstracFactory2.Modelos;

namespace PatronAbstracFactory2.ClasesContretas.windows
{
    public class buttonWindos : IButton
    {
        public void Render()
        {
            Console.WriteLine( " Button desde W10");
        }
    }
}
