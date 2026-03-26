using System;
using System.Collections.Generic;
using System.Text;
using PatronAFSemana10.ReglasGUI;

namespace PatronAFSemana10.W11.Thema_la_facoria_
{
    public  class themeW : Ithema
    {
        public IButton CrearButton()
        {
            return new ButtonW();
        }

        public Idesplegable CrearDesplegable()
        {
            return new DesplegableW();
        }

        public ITextBox CrearTextBox()
        {
           return new TextBoxW();
        }
    }
}
