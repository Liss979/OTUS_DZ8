namespace DZ8_IAV
{
    public class FileArgs : EventArgs
    {
        public string FileName { get; }
        public bool Cancel { get; set; } // Для управления отменой
        public FileArgs(string fileName)
        {
            ArgumentNullException.ThrowIfNull(fileName);
            FileName = fileName;
        }
    }
}
