using System;

namespace BlazorApp2.Json
{
    public class Post
    {
        public int Id { get; set; }
        public string Slug { get; set; }
        public string Url { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string Image { get; set; }
        public string Thumbnail { get; set; }
        public string Status { get; set; }
        public string Category { get; set; }
        public DateTime? PublishedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int UserId { get; set; }
    }
}

