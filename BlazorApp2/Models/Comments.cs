using System;   
namespace BlazorApp2.Models
{
    public class Comments
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        public int UserId { get; set; }
        public string Body { get; set; }

    }
}
