using AnimalShelter.Models;
using System.Data.SqlClient;

namespace AnimalShelter.Data
{
    public class AdopterRepository : IRepository<Adoptator>
    {
        public async Task<IEnumerable<Adoptator>> GetAllAsync()
        {
            return await Task.Run(() =>
            {
                var adopters = new List<Adoptator>();
                string query = "SELECT IdAdoptator, Nume, Prenume, Telefon, Email FROM Adoptatori";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                adopters.Add(new Adoptator
                                {
                                    IdAdoptator = (int)reader["IdAdoptator"],
                                    Nume = reader["Nume"].ToString() ?? "",
                                    Prenume = reader["Prenume"].ToString() ?? "",
                                    Telefon = reader["Telefon"].ToString() ?? "",
                                    Email = reader["Email"].ToString() ?? ""
                                });
                            }
                        }
                    }
                }
                return adopters;
            });
        }

        public async Task<Adoptator?> GetByIdAsync(int id)
        {
            return await Task.Run(() =>
            {
                string query = "SELECT IdAdoptator, Nume, Prenume, Telefon, Email FROM Adoptatori WHERE IdAdoptator = @Id";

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
                                return new Adoptator
                                {
                                    IdAdoptator = (int)reader["IdAdoptator"],
                                    Nume = reader["Nume"].ToString() ?? "",
                                    Prenume = reader["Prenume"].ToString() ?? "",
                                    Telefon = reader["Telefon"].ToString() ?? "",
                                    Email = reader["Email"].ToString() ?? ""
                                };
                            }
                        }
                    }
                }
                return null;
            });
        }

        public async Task<int> AddAsync(Adoptator entity)
        {
            return await Task.Run(() =>
            {
                string query = @"INSERT INTO Adoptatori (Nume, Prenume, Telefon, Email) 
                                VALUES (@Nume, @Prenume, @Telefon, @Email);
                                SELECT SCOPE_IDENTITY();";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Nume", entity.Nume);
                        cmd.Parameters.AddWithValue("@Prenume", entity.Prenume);
                        cmd.Parameters.AddWithValue("@Telefon", entity.Telefon);
                        cmd.Parameters.AddWithValue("@Email", entity.Email);

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            });
        }

        public async Task<bool> UpdateAsync(Adoptator entity)
        {
            return await Task.Run(() =>
            {
                string query = @"UPDATE Adoptatori SET Nume = @Nume, Prenume = @Prenume, 
                                Telefon = @Telefon, Email = @Email WHERE IdAdoptator = @Id";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", entity.IdAdoptator);
                        cmd.Parameters.AddWithValue("@Nume", entity.Nume);
                        cmd.Parameters.AddWithValue("@Prenume", entity.Prenume);
                        cmd.Parameters.AddWithValue("@Telefon", entity.Telefon);
                        cmd.Parameters.AddWithValue("@Email", entity.Email);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            });
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await Task.Run(() =>
            {
                string query = "DELETE FROM Adoptatori WHERE IdAdoptator = @Id";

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

        public async Task<bool> EmailExistsAsync(string email, int excludeId = 0)
        {
            return await Task.Run(() =>
            {
                string query = excludeId > 0
                    ? "SELECT COUNT(*) FROM Adoptatori WHERE Email = @Email AND IdAdoptator != @ExcludeId"
                    : "SELECT COUNT(*) FROM Adoptatori WHERE Email = @Email";

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        if (excludeId > 0)
                            cmd.Parameters.AddWithValue("@ExcludeId", excludeId);

                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            });
        }
    }
}
