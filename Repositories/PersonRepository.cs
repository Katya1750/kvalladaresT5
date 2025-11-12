namespace kvalladaresT5.Repositories;

public class PersonRepository
{
    private readonly SQLiteAsyncConnection _database;

    public PersonRepository(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<Persona>().Wait(); //crea la tabla si no existe
    }

    public Task<int> addPersonaAsync(Persona persona)
    {
        if (string.IsNullOrWhiteSpace(persona.nombre))
            throw new Exception("El nombre no puede estar vacio");

        return _database.InsertAsync(persona);
    }

    public Task<List<Persona>> GetPersonasAsync()
    {
        return _database.Table<Persona>().ToListAsync();
    }

    //EDITAR

    public Task<int> UpdatePersonaAsync(Persona persona)
    {
        return _database.UpdateAsync(persona);
    }

    //ELIMINAR
    public Task DeletePersonaAsync(Persona persona)
    {
        return _database.DeleteAsync(persona);
    }
}

