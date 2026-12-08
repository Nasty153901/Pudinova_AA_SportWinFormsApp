using System;
using System.Collections.Generic;
using System.Text;

namespace SportWinFormsApp1.Models.Attributes;

public class ColumnVisibleAttribute : Attribute
{
    public bool Value { get; set; }

    public ColumnVisibleAttribute(bool value)
    {
        Value = value;
    }
}
