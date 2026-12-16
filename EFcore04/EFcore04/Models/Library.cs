using System;
using System.Collections.Generic;
using System.Text;

namespace EFcore04.Models;

public class Library
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;

    public ICollection<Book> Books { get; set; } = new List<Book>();
}

