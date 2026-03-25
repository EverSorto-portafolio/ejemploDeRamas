using System;
using System.Collections.Generic;
using System.Text;
using PatronAbstracFactory2.ClasesContretas.Linux;
using PatronAbstracFactory2.Modelos;

namespace PatronAbstracFactory2.ClasesContretas.windows.themeW_factory_
{
    public class ThemeWindo : Ithema
    {
        public IButton CrearButton()
        {
            return new buttonWindos();
        }

        public ItexBox CrearcuadroDeTexto()
        {
            return new ItextWindows();
        }

        public IListaDesplegable CrearListaDesplegable()
        {
            return new ListaDesplegableWindows();
        }
    }
}

// una misma interfaz 