using System;
using System.Collections.Generic;
using System.Text;


    public class LogPost
    {
    public DateTime Dato { get; set; }
    public LogType Type { get; set; }
    public string Beskrivelse { get; set; }

    public LogPost(DateTime dato, LogType type, string beskrivelse)
    {
        Dato = dato;
        Type = type;
        Beskrivelse = beskrivelse;
    }


    public override string ToString()
    {
        return $"{Dato:dd-MM-yyyy}  {Type,-16} {Beskrivelse}";
    }
}







