using System;
using System.Collections.Generic;
using System.Text;
using PatronAbstracFactory2.Modelos;

namespace PatronAbstracFactory2.ClasesContretas.Mac
{
    public class TexboxMAc : ItexBox
    {
        public void Render()
        {
            Console.WriteLine("TextBox desde mac");
        }
    }
}
