using System;
using System.Collections.Generic;
using System.Text;
using PatronAFSemana10.ReglasGUI;

namespace PatronAFSemana10.Mac.themaMac
{
    public class ThemaMac : Ithema
    {
        public IButton CrearButton()
        {
            return new IbuttonMac();
        }

        public Idesplegable CrearDesplegable()
        {
            return new DesplegableMac();
        }

        public ITextBox CrearTextBox()
        {
            return new TextBoxDesdeMac();
        }
    }
}
