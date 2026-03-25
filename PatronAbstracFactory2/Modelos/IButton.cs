using System;
using System.Collections.Generic;
using System.Text;

namespace PatronAbstracFactory2.Modelos
{
// se va a definir el public para que las demas clases puedan implementarla
    public interface IButton
    {
        // vamos a generar un metodo para que se vea el boton
        void Render();
    }
}
