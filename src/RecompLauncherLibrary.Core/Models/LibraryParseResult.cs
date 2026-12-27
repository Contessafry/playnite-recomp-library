namespace RecompLauncherLibrary.Core.Models
{
    public sealed class LibraryParseResult
    {
        public bool Success { get; set; }

        public LibraryDocument Document { get; set; }

        public string Error { get; set; }

        public static LibraryParseResult Ok(LibraryDocument document)
        {
            return new LibraryParseResult
            {
                Success = true,
                Document = document ?? new LibraryDocument(),
                Error = null
            };
        }

        public static LibraryParseResult Fail(string error)
        {
            return new LibraryParseResult
            {
                Success = false,
                Document = new LibraryDocument(),
                Error = error ?? "Unknown parse error."
            };
        }
    }
}
