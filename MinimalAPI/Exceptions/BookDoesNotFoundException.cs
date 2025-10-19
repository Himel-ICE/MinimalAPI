namespace MinimalAPI.Exceptions
{
    public class BookDoesNotFoundException : Exception
    {
        public int id {  get; set; }
        public BookDoesNotFoundException(string message, int id) : base(message)
        {
            this.id = id;
        }
    }
}
