
using PatronAbstracFactory2.ClasesContretas.Linux.theme;
using PatronAbstracFactory2.ClasesContretas.Mac.ThemeMac_factory_;
using PatronAbstracFactory2.ClasesContretas.windows.themeW_factory_;
using PatronAbstracFactory2.Modelos;

Ithema gui = new TemaLinux();
// al ejecutar el metodo vamos a crear las intancias de los demasn objetos 
IButton boton = gui.CrearButton();
boton.Render();