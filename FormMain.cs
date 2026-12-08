using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using SportWinFormsApp1.Data;
using SportWinFormsApp1.Models;
using SportWinFormsApp1.Models.Activity;
using SportWinFormsApp1.Models.Attributes;
using SportWinFormsApp1.Services;
using SportWinFormsApp1.Extension;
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

            dataGridViewWorkout.ConfigureGrid<Workout>();
            dataGridViewWorkoutInterval.ConfigureGrid<WorkoutInterval>();
            
            _workoutService =workoutService;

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
            var workoutId = (int)dataGridViewWorkout.Rows[e.RowIndex].Cells[0].Value;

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
        private void ConfigureGrid<T>(DataGridView grid)
        {
            // Получаем информацию о типе T
            Type type = typeof(T);

            // Получаем все свойства типа
            PropertyInfo[] properties = type.GetProperties();

            // Перебираем свойства
            foreach (PropertyInfo property in properties)
            {
                // Получаем атрибуты свойства
                ColumnTitleAttribute? title =
                    property.GetCustomAttribute<ColumnTitleAttribute>();

                ColumnWidthAttribute? width =
                    property.GetCustomAttribute<ColumnWidthAttribute>();

                ColumnVisibleAttribute? visible =
                    property.GetCustomAttribute<ColumnVisibleAttribute>();

                // Создаём столбец
                DataGridViewTextBoxColumn column =
                    new DataGridViewTextBoxColumn();

                // Связываем столбец со свойством модели
                column.DataPropertyName = property.Name;

                // Если задан заголовок, используем его
                // Если атрибута нет, используем имя свойства
                column.HeaderText = title?.Value ?? property.Name;

                // Если задана ширина, устанавливаем её
                if (width != null)
                {
                    column.Width = width.Value;
                }

                // Если задана видимость, устанавливаем её
                // По умолчанию столбец отображается
                column.Visible = visible?.Value ?? false;

                // Добавляем столбец в таблицу
                grid.Columns.Add(column);
            }
        }



    }
}
