using PatronAFSemana10.Mac.themaMac;
using PatronAFSemana10.ReglasGUI;
using PatronAFSemana10.W11.Thema_la_facoria_;

Ithema thema = new ThemaMac();
IButton boton = thema.CrearButton();
ITextBox CajaTexto = thema.CrearTextBox();
Idesplegable desplegable = thema.CrearDesplegable();
boton.Render();
CajaTexto.Render();
desplegable.Render();


