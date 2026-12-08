using System;
using System.Collections.Generic;
using System.Text;

namespace SportWinFormsApp1.Models.Attributes;

public class ColumnTitleAttribute : Attribute
{
    public string Value { get; set; }

    public ColumnTitleAttribute(string value)
    {
        Value = value;
    }
}
