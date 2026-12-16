using System;
using System.Collections.Generic;
using System.Text;

namespace EFcore04.Models;

public class ArchivedBook
{
    public int Id { get; set; }
    public int OriginalBookId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string LibraryName { get; set; } = string.Empty;

    public bool WasAvailable { get; set; }
    public DateTime DeletedAt { get; set; }
}


