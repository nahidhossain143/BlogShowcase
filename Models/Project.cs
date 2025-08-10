using System.Collections.Generic;

namespace PortfolioBlogShowcase.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ShortDescription { get; set; }
        public string Description { get; set; }
        public int Year { get; set; }
        public List<string> Tags { get; set; }
        public string DemoUrl { get; set; }
    }
}
