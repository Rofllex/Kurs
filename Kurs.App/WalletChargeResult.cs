namespace Kurs.App
{
    public class WalletChargeResult
    {
        public WalletChargeResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }

        public bool Success { get; }
        public string Message { get; }
    }
}
