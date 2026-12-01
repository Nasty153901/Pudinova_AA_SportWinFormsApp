using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace SportWinFormsApp1.Data;

public class WorkoutContext : DbContext
{
    public DbSet<Workout> Workouts { get; set; }

    public DbSet<WorkoutInterval> WorkoutIntervals { get; set; }


    public WorkoutContext(DbContextOptions<WorkoutContext> options)
        : base(options)
    {
    }

    public WorkoutContext()
    {
    }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=workouts.db");
        }
    }
}

