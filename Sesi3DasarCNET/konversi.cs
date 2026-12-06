using System;
using System.Collections.Generic;
using System.Text;

namespace Sesi3DasarCNET
{
    public class konversi
    {
        public static string KonversiGrade(double skor) => skor switch
        {
            < 0 or > 100 => "Skor di luar rentang (0-100)",
            >= 85 => "A",
            >= 75 and < 85 => "B",
            >= 65 => "C",
            >= 50 => "D",
            _ => "E"
        };
    }
}
