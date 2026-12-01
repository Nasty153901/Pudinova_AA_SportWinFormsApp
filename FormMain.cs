using System.Diagnostics;
using System.Text.Json;
using SportWinFormsApp1.Data;
using SportWinFormsApp1.Models;
using SportWinFormsApp1.Models.Activity;
using SportWinFormsApp1.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SportWinFormsApp1
{
    public partial class FormMain : Form
    {
        private readonly Service<Workout> _workoutService;
        private readonly Service<WorkoutInterval> _workoutIntervalService;

        public FormMain(Service<Workout> workoutService, Service<WorkoutInterval> workoutIntervalService)
        {
            InitializeComponent();

            _workoutService=workoutService;

            _workoutIntervalService = workoutIntervalService;


            LoadWorkouts();
        }
        private void LoadWorkouts()
        {
            workoutBindingSource.DataSource = _workoutService.GetAll();
        }
        private void LoadWorkoutIntervals(int workoutId)
        {
            windowDataBindingSource.DataSource = _workoutIntervalService.Get(x => x.WorkoutId == workoutId);
        }

        private void открытьФайлToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                var fileName = openFileDialog1.FileName;
                try
                {
                    var content = File.ReadAllText(fileName);

                    var data = JsonSerializer.Deserialize<ActivityModel>(content);

                    if (data == null || data.DeviceLog == null)
                    {
                        MessageBox.Show("Пустой файл");
                    }

                    //...
                    var header = data.DeviceLog.Header;


                   var workout = _workoutService.Add(new Workout
                    {
                        FileName = Path.GetFileName(fileName),
                        Distance = header.Distance,
                        Time = header.DateTime
                    });

                    var workoutIntervals = data.DeviceLog.Windows.Select(x => new WorkoutInterval
                    {
                        WorkoutId= workout.Id,
                        Duration = x.Window.Duration,
                        Distance = x.Window.Distance,
                        AvgSpeed = x.Window.Speed.FirstOrDefault()?.Avg ?? 0,
                        MaxSpeed = x.Window.Speed.FirstOrDefault()?.Max ?? 0,
                        MinSpeed = x.Window.Speed.FirstOrDefault()?.Min ?? 0,

                    }).ToList();

                    foreach (var interval in workoutIntervals)
                    {
                        _workoutIntervalService.Add(interval);
                    }

                    LoadWorkouts();
                    LoadWorkoutIntervals(workout.Id);



                    //listBox1.Items.Add($"Имя файла: {Path.GetFileName(fileName)}");
                    //listBox1.Items.Add($"Дистанция: {data.DeviceLog.Header.Distance}");
                    //listBox1.Items.Add($"Время тренировки: {data.DeviceLog.Header.DateTime.ToString("dd.MM.yyyy HH:mm:ss")}");


                    //dataGridView1.DataSource = data.DeviceLog.Windows.Select(x => new WindowData
                    //{
                    //    Duration = x.Window.Duration,
                    //    Distance = x.Window.Distance,
                    //    AvgSpeed = x.Window.Speed.FirstOrDefault()?.Avg ?? 0,
                    //    MaxSpeed = x.Window.Speed.FirstOrDefault()?.Max ?? 0,
                    //    MinSpeed = x.Window.Speed.FirstOrDefault()?.Min ?? 0,

                    //}).ToList();


                }



                catch (Exception ex)
                {
                    MessageBox.Show($"Некорректный файл ({ex.Message})");
                }

               

               

                var i = 0;


            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var workoutId = (int)dataGridView2.Rows[e.RowIndex].Cells[0].Value;

            var workout = _workoutService.GetById(workoutId);


            if(workout != null)
            {
                listBox1.Items.Clear();
                listBox1.Items.Add($"Имя файла: {workout.FileName}");
                listBox1.Items.Add($"Дистанция: {workout.Distance}");
                listBox1.Items.Add($"Время тренировки: {workout.Time.ToString("dd.MM.yyyy HH:mm:ss")}");
                
            }

            LoadWorkoutIntervals(workoutId);
                
        }
      

    }
}
