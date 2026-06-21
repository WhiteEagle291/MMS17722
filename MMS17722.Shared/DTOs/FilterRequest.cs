using System;
using System.Collections.Generic;
using System.Text;

namespace MMS17722.Shared.DTOs;

public class FilterRequest
{
    public string ImageId { get; set; } = string.Empty;

    public string FilterName { get; set; } = string.Empty;

    public Dictionary<string, object>? Parameters { get; set; }
}