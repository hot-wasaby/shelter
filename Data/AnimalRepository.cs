using AnimalShelter.Models;
using System.Data;
using System.Data.SqlClient;

namespace AnimalShelter.Data
{
    public class AnimalRepository : IRepository<Animal>
    {
        public async Task<IEnumerable<Animal>> GetAllAsync()
        {
            return await Task.Run(() =>
            {
                var animals = new List<Animal>();
                string query = "SELECT IdAnimal, Nume, Specie, Rasa, Varsta, StatusAdoptie FROM Animals";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                animals.Add(new Animal
                                {
                                    IdAnimal = (int)reader["IdAnimal"],
                                    Nume = reader["Nume"].ToString() ?? "",
                                    Specie = reader["Specie"].ToString() ?? "",
                                    Rasa = reader["Rasa"].ToString() ?? "",
                                    Varsta = (int)reader["Varsta"],
                                    StatusAdoptie = reader["StatusAdoptie"].ToString() ?? "Disponibil"
                                });
                            }
                        }
                    }
                }
                return animals;
            });
        }

        public async Task<Animal?> GetByIdAsync(int id)
        {
            return await Task.Run(() =>
            {
                string query = "SELECT IdAnimal, Nume, Specie, Rasa, Varsta, StatusAdoptie FROM Animals WHERE IdAnimal = @Id";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Animal
                                {
                                    IdAnimal = (int)reader["IdAnimal"],
                                    Nume = reader["Nume"].ToString() ?? "",
                                    Specie = reader["Specie"].ToString() ?? "",
                                    Rasa = reader["Rasa"].ToString() ?? "",
                                    Varsta = (int)reader["Varsta"],
                                    StatusAdoptie = reader["StatusAdoptie"].ToString() ?? "Disponibil"
                                };
                            }
                        }
                    }
                }
                return null;
            });
        }

        public async Task<int> AddAsync(Animal entity)
        {
            return await Task.Run(() =>
            {
                string query = @"INSERT INTO Animals (Nume, Specie, Rasa, Varsta, StatusAdoptie) 
                                VALUES (@Nume, @Specie, @Rasa, @Varsta, @StatusAdoptie);
                                SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Nume", entity.Nume);
                        cmd.Parameters.AddWithValue("@Specie", entity.Specie);
                        cmd.Parameters.AddWithValue("@Rasa", entity.Rasa);
                        cmd.Parameters.AddWithValue("@Varsta", entity.Varsta);
                        cmd.Parameters.AddWithValue("@StatusAdoptie", entity.StatusAdoptie);

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            });
        }

        public async Task<bool> UpdateAsync(Animal entity)
        {
            return await Task.Run(() =>
            {
                string query = @"UPDATE Animals SET Nume = @Nume, Specie = @Specie, Rasa = @Rasa, 
                                Varsta = @Varsta, StatusAdoptie = @StatusAdoptie WHERE IdAnimal = @Id";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", entity.IdAnimal);
                        cmd.Parameters.AddWithValue("@Nume", entity.Nume);
                        cmd.Parameters.AddWithValue("@Specie", entity.Specie);
                        cmd.Parameters.AddWithValue("@Rasa", entity.Rasa);
                        cmd.Parameters.AddWithValue("@Varsta", entity.Varsta);
                        cmd.Parameters.AddWithValue("@StatusAdoptie", entity.StatusAdoptie);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            });
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await Task.Run(() =>
            {
                string query = "DELETE FROM Animals WHERE IdAnimal = @Id";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            });
        }

        public async Task<IEnumerable<Animal>> SearchAsync(string searchTerm)
        {
            return await Task.Run(() =>
            {
                var animals = new List<Animal>();
                string query = @"SELECT IdAnimal, Nume, Specie, Rasa, Varsta, StatusAdoptie FROM Animals 
                               WHERE Nume LIKE @Search OR Specie LIKE @Search OR Rasa LIKE @Search";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Search", $"%{searchTerm}%");
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                animals.Add(new Animal
                                {
                                    IdAnimal = (int)reader["IdAnimal"],
                                    Nume = reader["Nume"].ToString() ?? "",
                                    Specie = reader["Specie"].ToString() ?? "",
                                    Rasa = reader["Rasa"].ToString() ?? "",
                                    Varsta = (int)reader["Varsta"],
                                    StatusAdoptie = reader["StatusAdoptie"].ToString() ?? "Disponibil"
                                });
                            }
                        }
                    }
                }
                return animals;
            });
        }
    }
}
