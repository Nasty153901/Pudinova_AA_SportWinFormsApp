using System;
using System.Collections.Generic;
using System.Text;

namespace SportWinFormsApp1.Models.Attributes;

public class ColumnWidthAttribute : Attribute
{
    public int Value { get; set; }

    public ColumnWidthAttribute(int value)
    {
        Value = value;
    }
}
