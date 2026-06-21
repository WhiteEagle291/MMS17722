using System;
using System.Collections.Generic;
using System.Text;

namespace MMS17722.Shared.DTOs;


public class BatchFilterRequest
{
    public string ImageId { get; set; } = string.Empty;

    public List<FilterRequest> Filters { get; set; }
        = new();
}