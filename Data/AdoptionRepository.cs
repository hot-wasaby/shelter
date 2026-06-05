using AnimalShelter.Models;
using System.Data.SqlClient;

namespace AnimalShelter.Data
{
    public class AdoptionRepository : IRepository<Adoptie>
    {
        public async Task<IEnumerable<Adoptie>> GetAllAsync()
        {
            return await Task.Run(() =>
            {
                var adoptions = new List<Adoptie>();
                string query = "SELECT IdAdoptie, IdAnimal, IdAdoptator, DataAdoptie, TaxaAchitata FROM Adoptii";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                adoptions.Add(new Adoptie
                                {
                                    IdAdoptie = (int)reader["IdAdoptie"],
                                    IdAnimal = (int)reader["IdAnimal"],
                                    IdAdoptator = (int)reader["IdAdoptator"],
                                    DataAdoptie = (DateTime)reader["DataAdoptie"],
                                    TaxaAchitata = (decimal)reader["TaxaAchitata"]
                                });
                            }
                        }
                    }
                }
                return adoptions;
            });
        }

        public async Task<Adoptie?> GetByIdAsync(int id)
        {
            return await Task.Run(() =>
            {
                string query = "SELECT IdAdoptie, IdAnimal, IdAdoptator, DataAdoptie, TaxaAchitata FROM Adoptii WHERE IdAdoptie = @Id";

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
                                return new Adoptie
                                {
                                    IdAdoptie = (int)reader["IdAdoptie"],
                                    IdAnimal = (int)reader["IdAnimal"],
                                    IdAdoptator = (int)reader["IdAdoptator"],
                                    DataAdoptie = (DateTime)reader["DataAdoptie"],
                                    TaxaAchitata = (decimal)reader["TaxaAchitata"]
                                };
                            }
                        }
                    }
                }
                return null;
            });
        }

        public async Task<int> AddAsync(Adoptie entity)
        {
            return await Task.Run(() =>
            {
                string query = @"INSERT INTO Adoptii (IdAnimal, IdAdoptator, DataAdoptie, TaxaAchitata) 
                                VALUES (@IdAnimal, @IdAdoptator, @DataAdoptie, @TaxaAchitata);
                                SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@IdAnimal", entity.IdAnimal);
                        cmd.Parameters.AddWithValue("@IdAdoptator", entity.IdAdoptator);
                        cmd.Parameters.AddWithValue("@DataAdoptie", entity.DataAdoptie);
                        cmd.Parameters.AddWithValue("@TaxaAchitata", entity.TaxaAchitata);

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            });
        }

        public async Task<bool> UpdateAsync(Adoptie entity)
        {
            return await Task.Run(() =>
            {
                string query = @"UPDATE Adoptii SET IdAnimal = @IdAnimal, IdAdoptator = @IdAdoptator, 
                                DataAdoptie = @DataAdoptie, TaxaAchitata = @TaxaAchitata WHERE IdAdoptie = @Id";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", entity.IdAdoptie);
                        cmd.Parameters.AddWithValue("@IdAnimal", entity.IdAnimal);
                        cmd.Parameters.AddWithValue("@IdAdoptator", entity.IdAdoptator);
                        cmd.Parameters.AddWithValue("@DataAdoptie", entity.DataAdoptie);
                        cmd.Parameters.AddWithValue("@TaxaAchitata", entity.TaxaAchitata);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            });
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await Task.Run(() =>
            {
                string query = "DELETE FROM Adoptii WHERE IdAdoptie = @Id";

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

        public async Task<bool> IsDuplicateAsync(int animalId, int adoptorId)
        {
            return await Task.Run(() =>
            {
                string query = "SELECT COUNT(*) FROM Adoptii WHERE IdAnimal = @AnimalId AND IdAdoptator = @AdoptorId";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@AnimalId", animalId);
                        cmd.Parameters.AddWithValue("@AdoptorId", adoptorId);

                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            });
        }

        public async Task<IEnumerable<Adoptie>> GetByAnimalAsync(int animalId)
        {
            return await Task.Run(() =>
            {
                var adoptions = new List<Adoptie>();
                string query = "SELECT IdAdoptie, IdAnimal, IdAdoptator, DataAdoptie, TaxaAchitata FROM Adoptii WHERE IdAnimal = @AnimalId";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@AnimalId", animalId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                adoptions.Add(new Adoptie
                                {
                                    IdAdoptie = (int)reader["IdAdoptie"],
                                    IdAnimal = (int)reader["IdAnimal"],
                                    IdAdoptator = (int)reader["IdAdoptator"],
                                    DataAdoptie = (DateTime)reader["DataAdoptie"],
                                    TaxaAchitata = (decimal)reader["TaxaAchitata"]
                                });
                            }
                        }
                    }
                }
                return adoptions;
            });
        }
    }
}
