
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

[XmlRoot("Messungen")]
public class MessungsCollection
{
    [XmlElement("Messung")]
    public List<Messung> Items { get; set; } = new();

    public bool Add(Messung m)
    {
        if (m == null) return false;

        // Prüfen, ob Messung bereits existiert
        if (Contains(m))
            return false;

        Items.Add(m);

        // Nach dem Einfügen sortieren (aufsteigend nach Zeitstempel)
        Items.Sort((a, b) => a.Zeitstempel.CompareTo(b.Zeitstempel));

        return true;
    }

    public bool Contains(Messung m)
        => Items.Exists(x => x.Zeitstempel == m.Zeitstempel);

    // ---------- XML SERIALISIERUNG -----------------

    public void Save(string filePath)
    {
        var serializer = new XmlSerializer(typeof(MessungsCollection));
        using var stream = new FileStream(filePath, FileMode.Create);
        serializer.Serialize(stream, this);
    }

    public static MessungsCollection Load(string filePath)
    {
        var serializer = new XmlSerializer(typeof(MessungsCollection));
        using var stream = new FileStream(filePath, FileMode.Open);
        return (MessungsCollection)serializer.Deserialize(stream);
    }
}
