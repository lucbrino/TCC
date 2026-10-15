namespace BuffetRental.Exceptions
{
    public class UnauthorizedException : AppException
    {
        public UnauthorizedException(string message = "E-mail ou senha inválidos.") : base(message)
        {
        }
    }
}
