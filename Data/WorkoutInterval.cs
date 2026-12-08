using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using SportWinFormsApp1.Models.Attributes;

namespace SportWinFormsApp1.Data;

public class WorkoutInterval
{
    [Key]
    public int Id { get; set; }
    public int WorkoutId { get; set; }
    [ColumnTitle("Общая дистанция")]
    [ColumnVisible(true)]
    [ColumnWidth(200)]
    public int Distance { get; set; }
    [ColumnTitle("Продолжительность")]
    [ColumnVisible(true)]
    [ColumnWidth(200)]
    public double Duration { get; set; }
    [ColumnTitle("Средняя скорость")]
    [ColumnVisible(true)]
    [ColumnWidth(200)]
    public double AvgSpeed { get; set; }
    [ColumnTitle("Максимальная скорость")]
    [ColumnVisible(true)]
    [ColumnWidth(200)]
    public double MaxSpeed { get; set; }
    [ColumnTitle("Минимальная скорость")]
    [ColumnVisible(true)]
    [ColumnWidth(200)]
    public double MinSpeed { get; set; }

}
