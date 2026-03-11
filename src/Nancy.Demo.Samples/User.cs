namespace Nancy.Demo.Samples
{
using System.Collections.Generic;

    public class User
    {
        public string UserName { get; set; }

        public IEnumerable<string> Claims { get; set; }
    }
}
