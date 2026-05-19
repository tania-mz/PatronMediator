namespace AeropuertoMediator
{
    public class TorreControl : IMediator
    {
        private Avion avion;
        private Pista pista;

        public void RegistrarAvion(Avion avion)
        {
            this.avion = avion;
        }

        public void RegistrarPista(Pista pista)
        {
            this.pista = pista;
        }

        public void Enviar(string mensaje, Colleague colleague)
        {
            if (colleague == avion)
            {
                Console.WriteLine("[TORRE] Mensaje recibido del avión.");

                if (pista.Disponible)
                {
                    pista.Disponible = false;

                    avion.Recibir("Permiso concedido para aterrizar.");
                    pista.Recibir("Prepararse para aterrizaje.");
                }
                else
                {
                    avion.Recibir("Espere, pista ocupada.");
                }
            }
        }
    }
}