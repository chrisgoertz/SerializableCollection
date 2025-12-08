
using System;
using System.Xml.Serialization;

public class Messung : IEquatable<Messung>
{
    public double Wert1 { get; set; }
    public double Wert2 { get; set; }

    public DateTime Zeitstempel { get; set; }

    public Messung() { }

    public Messung(double wert1, double wert2, DateTime zeitstempel)
    {
        Wert1 = wert1;
        Wert2 = wert2;
        Zeitstempel = zeitstempel;
    }

    public bool Equals(Messung other)
    {
        if (other == null) return false;
        return Zeitstempel == other.Zeitstempel;
    }

    public override bool Equals(object obj) => Equals(obj as Messung);

    // ⚠ Sichere HashCode-Version für .NET 8
    public override int GetHashCode()
    {
        return Zeitstempel.GetHashCode();
    }
}
