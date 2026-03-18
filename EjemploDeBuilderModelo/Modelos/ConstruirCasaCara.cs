using System;
using System.Collections.Generic;
using System.Text;

namespace EjemploDeBuilderModelo.Modelos
{
    public  class ConstruirCasaCara
    {
        ICasCara _IcasaCara;

        public ConstruirCasaCara(ICasCara IcasaCara)
        {
            _IcasaCara = IcasaCara;
        }


        public void ConsturirCasaCara() {

            _IcasaCara.plantas(2);
         
            _IcasaCara.Puertas(12);
            _IcasaCara.Cuartos(1);
            _IcasaCara.Metroscuadrados(500);
         
        }

    }
}
