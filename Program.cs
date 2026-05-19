using AeropuertoMediator;

class Program
{
    static void Main(string[] args)
    {
        TorreControl torre = new TorreControl();

        Avion avion1 = new Avion("A320", torre);
        Pista pista1 = new Pista("Pista Norte", torre);

        torre.RegistrarAvion(avion1);
        torre.RegistrarPista(pista1);

        avion1.Enviar("Solicito permiso para aterrizar.");
    }
}