namespace AeropuertoMediator
{
    public interface IMediator
    {
        void Enviar(string mensaje, Colleague colleague);
    }
}