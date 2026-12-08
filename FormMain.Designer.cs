namespace SportWinFormsApp1
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            openFileDialog1 = new OpenFileDialog();
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            открытьФайлToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItem = new ToolStripMenuItem();
            listBox1 = new ListBox();
            dataGridViewWorkoutInterval = new DataGridView();
            windowDataBindingSource = new BindingSource(components);
            windowDataBindingSource1 = new BindingSource(components);
            label1 = new Label();
            label2 = new Label();
            workoutBindingSource = new BindingSource(components);
            windowDataBindingSource3 = new BindingSource(components);
            windowDataBindingSource2 = new BindingSource(components);
            workoutContextBindingSource = new BindingSource(components);
            dataGridViewWorkout = new DataGridView();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWorkoutInterval).BeginInit();
            ((System.ComponentModel.ISupportInitialize)windowDataBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)windowDataBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)workoutBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)windowDataBindingSource3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)windowDataBindingSource2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)workoutContextBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWorkout).BeginInit();
            SuspendLayout();
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = "Json|*.json";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1300, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { открытьФайлToolStripMenuItem, выходToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(59, 24);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // открытьФайлToolStripMenuItem
            // 
            открытьФайлToolStripMenuItem.Name = "открытьФайлToolStripMenuItem";
            открытьФайлToolStripMenuItem.Size = new Size(189, 26);
            открытьФайлToolStripMenuItem.Text = "Открыть файл";
            открытьФайлToolStripMenuItem.Click += открытьФайлToolStripMenuItem_Click;
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(189, 26);
            выходToolStripMenuItem.Text = "Выход";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(713, 49);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(413, 184);
            listBox1.TabIndex = 1;
            // 
            // dataGridViewWorkoutInterval
            // 
            dataGridViewWorkoutInterval.AutoGenerateColumns = false;
            dataGridViewWorkoutInterval.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewWorkoutInterval.DataSource = windowDataBindingSource;
            dataGridViewWorkoutInterval.Location = new Point(12, 274);
            dataGridViewWorkoutInterval.Name = "dataGridViewWorkoutInterval";
            dataGridViewWorkoutInterval.RowHeadersWidth = 51;
            dataGridViewWorkoutInterval.Size = new Size(840, 374);
            dataGridViewWorkoutInterval.TabIndex = 2;
            // 
            // windowDataBindingSource
            // 
            windowDataBindingSource.DataSource = typeof(Models.WindowData);
            // 
            // windowDataBindingSource1
            // 
            windowDataBindingSource1.DataSource = typeof(Models.WindowData);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(713, 19);
            label1.Name = "label1";
            label1.Size = new Size(155, 20);
            label1.TabIndex = 3;
            label1.Text = "Общая информация:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 236);
            label2.Name = "label2";
            label2.Size = new Size(166, 20);
            label2.TabIndex = 4;
            label2.Text = "Данные о тренировке:";
            // 
            // workoutBindingSource
            // 
            workoutBindingSource.DataSource = typeof(Data.Workout);
            // 
            // windowDataBindingSource3
            // 
            windowDataBindingSource3.DataSource = typeof(Models.WindowData);
            // 
            // windowDataBindingSource2
            // 
            windowDataBindingSource2.DataSource = typeof(Models.WindowData);
            // 
            // workoutContextBindingSource
            // 
            workoutContextBindingSource.DataSource = typeof(Data.WorkoutContext);
            // 
            // dataGridViewWorkout
            // 
            dataGridViewWorkout.AutoGenerateColumns = false;
            dataGridViewWorkout.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewWorkout.DataSource = workoutBindingSource;
            dataGridViewWorkout.Location = new Point(12, 31);
            dataGridViewWorkout.Name = "dataGridViewWorkout";
            dataGridViewWorkout.RowHeadersWidth = 51;
            dataGridViewWorkout.Size = new Size(606, 202);
            dataGridViewWorkout.TabIndex = 5;
            dataGridViewWorkout.CellContentClick += dataGridView2_CellContentClick;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1300, 679);
            Controls.Add(dataGridViewWorkout);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridViewWorkoutInterval);
            Controls.Add(listBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormMain";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWorkoutInterval).EndInit();
            ((System.ComponentModel.ISupportInitialize)windowDataBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)windowDataBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)workoutBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)windowDataBindingSource3).EndInit();
            ((System.ComponentModel.ISupportInitialize)windowDataBindingSource2).EndInit();
            ((System.ComponentModel.ISupportInitialize)workoutContextBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWorkout).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private OpenFileDialog openFileDialog1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem открытьФайлToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ListBox listBox1;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private BindingSource windowDataBindingSource;
        private DataGridViewTextBoxColumn speedDataGridViewTextBoxColumn;
        private BindingSource windowDataBindingSource1;
        private DataGridView dataGridViewWorkout;
        private DataGridView dataGridViewWorkoutInterval;
        private BindingSource windowDataBindingSource3;
        private BindingSource windowDataBindingSource2;
        private BindingSource workoutBindingSource;
        private BindingSource workoutContextBindingSource;
    }
}
