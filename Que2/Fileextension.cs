namespace Que2;

using System;
using System.Collections.Generic;

public class Extension
{
   
    public static readonly Dictionary<string, string> Extensions =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { ".mp4", "MPEG-4 Video File" },
            { ".mov", "Apple QuickTime Movie" },
            { ".avi", "Audio Video Interleave File" },
            { ".m4a", "MPEG-4 Audio" },
            { ".csv", "Comma Separated Values" },
            { ".mp3", "MP3 Audio File" },
            { ".wav", "Waveform Audio File" },
            { ".flac", "Free Lossless Audio Codec File" },
            { ".txt", "Plain Text File" },
            { ".docx", "Microsoft Word Document" },
            { ".xlsx", "Microsoft Excel Spreadsheet" },
            { ".pptx", "Microsoft PowerPoint Presentation" },
            { ".pdf", "Portable Document Format" },
            { ".jpg", "JPEG Image File" },
            { ".jpeg", "JPEG Image File" },
            { ".png", "Portable Network Graphic" },
            { ".gif", "Graphics Interchange Format" },
            { ".zip", "Compressed Archive" },
            { ".rar", "RAR Compressed Archive" },
            { ".exe", "Windows Executable Application" },
            { ".html", "HyperText Markup Language File" },
            { ".css", "Cascading Style Sheets File" },
            { ".js", "JavaScript File" }
        };


}