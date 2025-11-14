using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

[XmlRoot("Messungen")]
public class MessungsCollection
{
    [XmlElement("Messung")]
    public List<Messung> Items { get; set; } = new();

    /// <summary>
    /// Fügt eine Messung hinzu, wenn sie noch nicht existiert.
    /// </summary>
    public bool Add(Messung m)
    {
        if (m == null) return false;

        if (Contains(m))
            return false;

        Items.Add(m);
        return true;
    }

    /// <summary>
    /// Prüft, ob eine Messung bereits vorhanden ist.
    /// </summary>
    public bool Contains(Messung m) =>
    Items.Exists(x => x.Equals(m));

    // -------------------------
    // XML SERIALISIERUNG
    // -------------------------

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
