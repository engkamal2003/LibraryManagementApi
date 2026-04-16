using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LibraryManagementApi.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public int PublishedYear { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public string Category { get; set; }
    }
}