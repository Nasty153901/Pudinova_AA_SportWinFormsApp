using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SportWinFormsApp1.Data;

public class WorkoutInterval
{
    [Key]
    public int Id { get; set; }
    public int WorkoutId { get; set; }
    public int Distance { get; set; }
    public double Duration { get; set; }
    public double AvgSpeed { get; set; }
    public double MaxSpeed { get; set; }
    public double MinSpeed { get; set; }

}
