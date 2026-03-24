using System.Diagnostics;

namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            string path = txtPath.Text;
            string extension = txtExtension.Text;

            if (!Directory.Exists(path))
            {
                MessageBox.Show("Папка не знайдена!");
                return;
            }

            if (!extension.StartsWith("."))
                extension = "." + extension;

            // 🔹 Послідовний варіант
            var sw1 = Stopwatch.StartNew();

            int sequentialCount = CountFilesSequential(path, extension);

            sw1.Stop();

            lblSequential.Text = $"Sequential: {sequentialCount} файлів, {sw1.ElapsedMilliseconds} мс";

            // 🔹 Паралельний варіант
            var sw2 = Stopwatch.StartNew();

            int parallelCount = await CountFilesParallel(path, extension);

            sw2.Stop();

            lblParallel.Text = $"Parallel: {parallelCount} файлів, {sw2.ElapsedMilliseconds} мс";
        }

        // 🔸 Послідовний пошук
        int CountFilesSequential(string path, string extension)
        {
            int count = 0;

            try
            {
                // файли в поточній папці
                count += Directory.GetFiles(path, "*" + extension).Length;

                // рекурсія по вкладених папках
                foreach (var dir in Directory.GetDirectories(path))
                {
                    count += CountFilesSequential(dir, extension);
                }
            }
            catch
            {
                // ігноруємо недоступні папки
            }

            return count;
        }

        // 🔸 Паралельний пошук
        async Task<int> CountFilesParallel(string path, string extension)
        {
            int count = 0;

            try
            {
                count += Directory.GetFiles(path, "*" + extension).Length;

                var subDirs = Directory.GetDirectories(path);

                var tasks = subDirs.Select(dir =>
                    Task.Run(() => CountFilesSequential(dir, extension))
                );

                var results = await Task.WhenAll(tasks);

                count += results.Sum();
            }
            catch
            {
                // ігноруємо помилки доступу
            }

            return count;
        }
    }
}
