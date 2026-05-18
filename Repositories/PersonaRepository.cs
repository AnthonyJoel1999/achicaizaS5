using SQLite;
using achicaizaS5.Models;

namespace achicaizaS5.Repositories
{
    public class PersonaRepository
    {
        string _dbPath;

        private SQLiteConnection _conn;

        public string Status { get; set; }

        private void Init()
        {
            if (_conn is not null)
                return;

            _conn = new SQLiteConnection(_dbPath);

            _conn.CreateTable<Persona>();
        }

        public PersonaRepository(string dbPath)
        {
            _dbPath = dbPath;
        }

        // INSERTAR
        public void AddPerson(string name)
        {
            try
            {
                Init();

                if (string.IsNullOrEmpty(name))
                    throw new Exception("El nombre no puede estar vacío.");

                Persona person = new()
                {
                    Name = name
                };

                _conn.Insert(person);

                Status = "Persona agregada correctamente";
            }
            catch (Exception ex)
            {
                Status = $"Error: {ex.Message}";
            }
        }

        // LISTAR
        public List<Persona> GetAllPersons()
        {
            try
            {
                Init();

                return _conn.Table<Persona>().ToList();
            }
            catch (Exception ex)
            {
                Status = $"Error: {ex.Message}";

                return new List<Persona>();
            }
        }

        // ELIMINAR
        public void DeletePerson(int id)
        {
            try
            {
                Init();

                _conn.Delete<Persona>(id);

                Status = "Persona eliminada correctamente";
            }
            catch (Exception ex)
            {
                Status = $"Error: {ex.Message}";
            }
        }

        // ACTUALIZAR
        public void UpdatePerson(int id, string newName)
        {
            try
            {
                Init();

                var person = _conn.Find<Persona>(id);

                if (person == null)
                    throw new Exception("Persona no encontrada");

                if (string.IsNullOrEmpty(newName))
                    throw new Exception("El nombre no puede estar vacío");

                person.Name = newName;

                _conn.Update(person);

                Status = "Persona actualizada correctamente";
            }
            catch (Exception ex)
            {
                Status = $"Error: {ex.Message}";
            }
        }
    }
}