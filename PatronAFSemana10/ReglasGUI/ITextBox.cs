using System;
using System.Collections.Generic;
using System.Text;

namespace PatronAFSemana10.ReglasGUI
{
   public interface ITextBox
    {
        // vamos a crear un metodo para 
        // encapsular la informacion
        // no me tengo interes en saber como 
        // se ejecuta => ejecucion como caja negra
        void Render(); // es para imprimir
    }
}
