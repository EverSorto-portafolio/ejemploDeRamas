// para crear una casa es necesario un modelo 
// el arqui me inidcara los planos 

// que es la herencia que tembien se implementa 
// el las implementaciones puedo decir que la clase padre o interfaz
// puede sustituir las clases hijas o las clases que la implementen

using EjemploDeBuilderModelo.Modelos;

ICasCara arquitecto = new PlanoCasaCara(); // la interfaz no de puede abstraer 
ConstruirCasaCara maestroDeObra = new(arquitecto);

maestroDeObra.ConsturirCasaCara();
ModeloCasa supervisar = arquitecto.modeloCasa();
supervisar.Mostrar();
