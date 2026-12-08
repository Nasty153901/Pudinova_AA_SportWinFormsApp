using System;
using System.Collections.Generic;
using System.Text;
using SportWinFormsApp1.Models.Attributes;

namespace SportWinFormsApp1.Data;

public class Workout
{
    [ColumnTitle("Id")]
    public int Id { get; set; }
    [ColumnTitle("Имя файла")]
    [ColumnVisible(true)]
    [ColumnWidth(200)]
    public string FileName { get; set; }
    [ColumnTitle("Дата и время")]
    [ColumnVisible(true)]
    [ColumnWidth(300)]
    public DateTime Time { get; set; }
    [ColumnTitle("Общая дистанция")]
    [ColumnVisible(true)]
    [ColumnWidth(200)]
    public int Distance { get; set; }

}
