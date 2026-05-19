namespace AeropuertoMediator
{
    public class Avion : Colleague
    {
        public string Nombre { get; set; }

        public Avion(string nombre, IMediator mediator)
            : base(mediator)
        {
            Nombre = nombre;
        }

        public void Enviar(string mensaje)
        {
            Console.WriteLine($"[AVIÓN {Nombre}] envía: {mensaje}");
            mediator.Enviar(mensaje, this);
        }

        public void Recibir(string mensaje)
        {
            Console.WriteLine($"[AVIÓN {Nombre}] recibe: {mensaje}");
        }
    }
}