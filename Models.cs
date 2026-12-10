namespace TruckDriverApp.Models;

// Petits attributs maison (remplacent ceux de sqlite-net, qui n'est plus utilisé)
[AttributeUsage(AttributeTargets.Class)]
public sealed class TableAttribute : Attribute
{
    public string Name { get; }
    public TableAttribute(string name) { Name = name; }
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class PrimaryKeyAttribute : Attribute { }

[AttributeUsage(AttributeTargets.Property)]
public sealed class AutoIncrementAttribute : Attribute { }

[AttributeUsage(AttributeTargets.Property)]
public sealed class IndexedAttribute : Attribute { }

public interface IEntity
{
    int Id { get; set; }
}

[Table("Months")]
public class Month : IEntity
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Year { get; set; }
}

[Table("Tranches")]
public class Tranche : IEntity
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [Indexed] public int MonthId { get; set; }
    public int Number { get; set; }
    public string Name { get; set; } = "";
    public bool IsComplete { get; set; }
}

[Table("Missions")]
public class Mission : IEntity
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [Indexed] public int MonthId { get; set; }
    [Indexed] public int TrancheId { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string Departure { get; set; } = "";
    public string Destination { get; set; } = "";
    public string Goods { get; set; } = "";   // marchandise transportée
    public string Payer { get; set; } = "";   // nom de celui qui donne l'argent (payeur)
    public double Amount { get; set; }
    public double Fees { get; set; }
}

[Table("Expenses")]
public class Expense : IEntity
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [Indexed] public int MissionId { get; set; }
    public string Label { get; set; } = "";
    public double Price { get; set; }
    public string PhotoPath { get; set; } = "";   // nom du fichier de la photo de preuve (gasoil)
}
