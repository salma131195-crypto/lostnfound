using System;

namespace lostnfound
{
    public class Item
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string ItemName { get; set; }
        public string Category { get; set; }
        public string Colour { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public string PhotoPath { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}