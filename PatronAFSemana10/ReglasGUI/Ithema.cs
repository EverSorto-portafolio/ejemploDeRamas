using System;
using System.Collections.Generic;
using System.Text;

namespace PatronAFSemana10.ReglasGUI
{
    public interface Ithema
    {
        IButton CrearButton();
        ITextBox CrearTextBox();
        Idesplegable CrearDesplegable();
    }
}
