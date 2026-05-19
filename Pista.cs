namespace AeropuertoMediator
{
    public class Pista : Colleague
    {
        public string Nombre { get; set; }

        public bool Disponible { get; set; } = true;

        public Pista(string nombre, IMediator mediator)
            : base(mediator)
        {
            Nombre = nombre;
        }

        public void Recibir(string mensaje)
        {
            Console.WriteLine($"[PISTA {Nombre}] recibe: {mensaje}");
        }
    }
}