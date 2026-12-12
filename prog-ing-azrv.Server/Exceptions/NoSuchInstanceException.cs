namespace prog_ing_azrv.Server.Exceptions
{
    public class NoSuchInstanceException:Exception
    {
        public NoSuchInstanceException():base("No such entity was found")
        {
            
        }

        public NoSuchInstanceException(string text):base(text)
        {
            
        }
    }
}
