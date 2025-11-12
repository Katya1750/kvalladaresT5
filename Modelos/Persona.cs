namespace kvalladaresT5.Modelos;

public class Persona
{
    [PrimaryKey, AutoIncrement]
    public int id { get; set; }

    public string nombre { get; set; }
}

