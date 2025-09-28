using DataLibrary;

namespace AppUI.Models
{
    internal class ReportDisplayItem
    {
        public int FileNumber { get; set; }
        public string FileName { get; set; }
        public int NumberOfCaptures { get; set; }
        public Report OriginalReport { get; set; }
    }
}
