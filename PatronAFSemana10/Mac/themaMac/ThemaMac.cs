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
            throw new NotImplementedException();
        }

        public ITextBox CrearTextBox()
        {
            throw new NotImplementedException();
        }
    }
}
