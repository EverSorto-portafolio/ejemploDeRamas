using System;
using System.Collections.Generic;
using System.Text;
using PatronAbstracFactory2.ClasesContretas.windows;
using PatronAbstracFactory2.Modelos;

namespace PatronAbstracFactory2.ClasesContretas.Mac.ThemeMac_factory_
{
    public class ThemeMac : Ithema
    {
        public IButton CrearButton()
        {
            return new ButtonMac();
        }

        public ItexBox CrearcuadroDeTexto()
        {
            return new TexboxMAc();
        }

        public IListaDesplegable CrearListaDesplegable()
        {
            return new ListaDesplegable();
        }
    }
}
