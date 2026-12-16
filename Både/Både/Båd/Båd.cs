using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;





public class Båd

{



    public string Navn { get; set; }
    public string BådModel { get; set; }
    public BådType Type { get; set; }
    public string SejlNummer { get; set; }
    public string MotorOplysninger { get; set; }
    public double Længde { get; set; }
    public double Bredde { get; set; }
    public double Dybgang { get; set; }
    public int Byggeår { get; set; }

    public Båd(string navn, string bådModel, BådType type, string sejlNummer,
               string motorOplysninger, double længde, double bredde, double dybgang, int byggeår)
    {
        Navn = navn;
        BådModel = bådModel;
        Type = type;
        SejlNummer = sejlNummer;
        MotorOplysninger = motorOplysninger;
        Længde = længde;
        Bredde = bredde;
        Dybgang = dybgang;
        Byggeår = byggeår;
    }



    public override string ToString()
    {
        string tekst = $"{"Navn:",-14}{Navn}\n" +
               $"{"Type:",-14}{Type}\n" +
               $"{"Model:",-14}{BådModel}\n" +
               $"{"Sejlnummer:",-14}{SejlNummer}\n" +
               $"{"Motor:",-14}{MotorOplysninger}\n" +
               $"{"Længde:",-14}{Længde} m\n" +
               $"{"Bredde:",-14}{Bredde} m\n" +
               $"{"Dybgang:",-14}{Dybgang} m\n" +
               $"{"Byggeår:",-14}{Byggeår}";

        tekst += "\n\nVedligeholdelseslog:";

        if (_log.Count == 0)
        {
            tekst += "\n  Ingen poster endnu.";
        }
        else
        {
            foreach (LogPost post in _log)
            {
                tekst += "\n  " + post;
            }
        }

        return tekst;
    }
    


    // Log.
    private List<LogPost> _log = new List<LogPost>();
    public IReadOnlyList<LogPost> Log
    {
        get { return _log.AsReadOnly(); }
    }
    public void TilføjLogPost(LogType type, string beskrivelse)
    {
        _log.Add(new LogPost(DateTime.Now, type, beskrivelse));
    }




}




