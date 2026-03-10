namespace DZ8_IAV
{
    public class DirectoryExplorer
    {
        public event EventHandler<FileArgs>? FileFound;

        public void StartScan(string targetDirectory)
        {
            // Настройки обхода для стабильности
            var options = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = true, // Пропускает папки без доступа
                AttributesToSkip = 0
                // AttributesToSkip = FileAttributes.System // Опционально: пропускаем системные файлы
            };

            if (targetDirectory == null) throw new ArgumentNullException(nameof(targetDirectory));

            if (!Directory.Exists(targetDirectory))
                throw new DirectoryNotFoundException($"Каталог не найден: {targetDirectory}");

            /* EnumerationOptions: В .NET 10 (как и в предыдущих версиях Core) в методе EnumerateFiles можно использовать класс EnumerationOptions. 
             * Он позволяет легко настроить пропуск битых ссылок или ошибок доступа (IgnoreInaccessible), чтобы сканер не падал на системных папках.*/


            foreach (var file in Directory.EnumerateFiles(targetDirectory, "*", options))         // SearchOption.AllDirectories
            {
                var args = new FileArgs(file);

                // Вызываем событие
                OnFileFound(args);                //FileFound?.Invoke(this, args); - вынесли отдельно чтобы событие поднималось в одном месте + расширяемость;

                // 4. Добавить возможность отмены дальнейшего поиска из обработчика == Проверяем, не выставил ли подписчик флаг отмены
                if (args.Cancel)
                    break;

            }
        }

        protected virtual void OnFileFound(FileArgs e)
        {
            FileFound?.Invoke(this, e);
        }
    }
}
