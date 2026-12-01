using System;
using System.Collections.Generic;
using System.Text;

namespace SportWinFormsApp1.Data;

public class Workout
{
    public int Id { get; set; }
    public string FileName { get; set; }
    public DateTime Time { get; set; }
    public int Distance { get; set; }

}
