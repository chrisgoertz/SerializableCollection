using System;
using System.Xml.Serialization;

public class Messung : IEquatable<Messung>
{
    public double Wert1 { get; set; }
    public double Wert2 { get; set; }

    public DateTime Startzeit { get; set; }
    public DateTime Endzeit { get; set; }

    public Messung() { }

    public Messung(double wert1, double wert2, DateTime start, DateTime ende)
    {
        Wert1 = wert1;
        Wert2 = wert2;
        Startzeit = start;
        Endzeit = ende;
    }

    public bool Equals(Messung other)
    {
        if (other == null) return false;

        return Startzeit == other.Startzeit &&
        Endzeit == other.Endzeit;
    }

    public override bool Equals(object obj) => Equals(obj as Messung);

    public override int GetHashCode() =>
    HashCode.Combine(Startzeit, Endzeit);
}
