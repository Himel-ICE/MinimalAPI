namespace MinimalAPI.Contracts
{
    public class ErrorRequest
    {
        public string Title { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
    }
}
