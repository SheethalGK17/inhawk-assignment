using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using PersonManagementSystem.Models;
using MySql.Data.MySqlClient;

namespace PersonManagementSystem.DAL
{
    public class PersonDAL
    {
        public DataTable GetPersonGrid()
        {
            const string sql = @"
SELECT
    p.PersonId,
    p.Name,
    TIMESTAMPDIFF(YEAR, p.DateOfBirth, CURDATE()) AS Age,
    p.DateOfBirth,
    s.StateName,
    d.DistrictName,
    o.OccupationName,
    GROUP_CONCAT(DISTINCT l.LanguageName ORDER BY l.LanguageName SEPARATOR ', ') AS Languages,
    p.Gender,
    p.MaritalStatus,
    p.HasLicense,
    p.LicenseNumber,
    p.ProfilePhoto,
    p.IsActive
FROM Persons p
INNER JOIN States s ON p.StateId = s.StateId
INNER JOIN Districts d ON p.DistrictId = d.DistrictId
INNER JOIN Occupations o ON p.OccupationId = o.OccupationId
LEFT JOIN PersonLanguages pl ON p.PersonId = pl.PersonId
LEFT JOIN Languages l ON pl.LanguageId = l.LanguageId
WHERE p.IsActive = 1
GROUP BY p.PersonId, p.Name, p.DateOfBirth, s.StateName, d.DistrictName, o.OccupationName, p.Gender, p.MaritalStatus, p.HasLicense, p.LicenseNumber, p.ProfilePhoto, p.IsActive
ORDER BY p.PersonId DESC;";

            var table = new DataTable();
            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand(sql, con))
            using (var adapter = new MySqlDataAdapter(cmd))
            {
                adapter.Fill(table);
            }

            return table;
        }

        public Person GetPersonById(int personId)
        {
            const string sql = @"
SELECT PersonId, Name, Address, StateId, DistrictId, OccupationId, HasLicense, LicenseNumber,
       DateOfBirth, Gender, MaritalStatus, SpouseName, ProfilePhoto, IsActive
FROM Persons
WHERE PersonId = @PersonId;";

            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@PersonId", personId);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new Person
                    {
                        PersonId = reader.GetInt32("PersonId"),
                        Name = reader.GetString("Name"),
                        Address = reader.GetString("Address"),
                        StateId = reader.GetInt32("StateId"),
                        DistrictId = reader.GetInt32("DistrictId"),
                        OccupationId = reader.GetInt32("OccupationId"),
                        HasLicense = reader.GetBoolean("HasLicense"),
                        LicenseNumber = reader.IsDBNull(reader.GetOrdinal("LicenseNumber")) ? null : reader.GetString("LicenseNumber"),
                        DateOfBirth = reader.GetDateTime("DateOfBirth"),
                        Gender = reader.GetString("Gender"),
                        MaritalStatus = reader.GetString("MaritalStatus"),
                        SpouseName = reader.IsDBNull(reader.GetOrdinal("SpouseName")) ? null : reader.GetString("SpouseName"),
                        ProfilePhoto = reader.IsDBNull(reader.GetOrdinal("ProfilePhoto")) ? null : reader.GetString("ProfilePhoto"),
                        IsActive = reader.GetBoolean("IsActive")
                    };
                }
            }
        }

        public List<int> GetLanguageIdsByPersonId(int personId)
        {
            var list = new List<int>();
            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand("SELECT LanguageId FROM PersonLanguages WHERE PersonId = @PersonId ORDER BY LanguageId;", con))
            {
                cmd.Parameters.AddWithValue("@PersonId", personId);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(reader.GetInt32("LanguageId"));
                    }
                }
            }

            return list;
        }

        public bool NameDobExists(string name, DateTime dob, int? excludePersonId = null)
        {
            var sql = "SELECT COUNT(1) FROM Persons WHERE Name = @Name AND DateOfBirth = @DateOfBirth";
            if (excludePersonId.HasValue)
            {
                sql += " AND PersonId <> @PersonId";
            }

            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Name", name.Trim());
                cmd.Parameters.AddWithValue("@DateOfBirth", dob.Date);
                if (excludePersonId.HasValue)
                {
                    cmd.Parameters.AddWithValue("@PersonId", excludePersonId.Value);
                }

                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int Insert(Person person, IEnumerable<int> languageIds)
        {
            using (var con = Db.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        const string sql = @"
INSERT INTO Persons
(Name, Address, StateId, DistrictId, OccupationId, HasLicense, LicenseNumber, DateOfBirth, Gender, MaritalStatus, SpouseName, ProfilePhoto, IsActive)
VALUES
(@Name, @Address, @StateId, @DistrictId, @OccupationId, @HasLicense, @LicenseNumber, @DateOfBirth, @Gender, @MaritalStatus, @SpouseName, @ProfilePhoto, 1);";

                        int personId;
                        using (var cmd = new MySqlCommand(sql, con, tx))
                        {
                            AddPersonParameters(cmd, person);
                            cmd.ExecuteNonQuery();
                            personId = Convert.ToInt32(cmd.LastInsertedId);
                        }

                        InsertLanguages(con, tx, personId, languageIds);
                        tx.Commit();
                        return personId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void Update(Person person, IEnumerable<int> languageIds)
        {
            using (var con = Db.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        const string sql = @"
UPDATE Persons
SET Name = @Name,
    Address = @Address,
    StateId = @StateId,
    DistrictId = @DistrictId,
    OccupationId = @OccupationId,
    HasLicense = @HasLicense,
    LicenseNumber = @LicenseNumber,
    DateOfBirth = @DateOfBirth,
    Gender = @Gender,
    MaritalStatus = @MaritalStatus,
    SpouseName = @SpouseName,
    ProfilePhoto = @ProfilePhoto
WHERE PersonId = @PersonId;";

                        using (var cmd = new MySqlCommand(sql, con, tx))
                        {
                            AddPersonParameters(cmd, person);
                            cmd.Parameters.AddWithValue("@PersonId", person.PersonId);
                            cmd.ExecuteNonQuery();
                        }

                        using (var deleteLang = new MySqlCommand("DELETE FROM PersonLanguages WHERE PersonId = @PersonId;", con, tx))
                        {
                            deleteLang.Parameters.AddWithValue("@PersonId", person.PersonId);
                            deleteLang.ExecuteNonQuery();
                        }

                        InsertLanguages(con, tx, person.PersonId, languageIds);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void DeleteSmart(int personId)
        {
            var person = GetPersonById(personId);
            if (person == null)
            {
                throw new InvalidOperationException("Person not found.");
            }

            var age = CalculateAge(person.DateOfBirth);
            using (var con = Db.CreateConnection())
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                {
                    try
                    {
                        if (age >= 60)
                        {
                            using (var cmd = new MySqlCommand("UPDATE Persons SET IsActive = 0 WHERE PersonId = @PersonId;", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@PersonId", personId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (var cmd = new MySqlCommand("DELETE FROM PersonLanguages WHERE PersonId = @PersonId;", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@PersonId", personId);
                                cmd.ExecuteNonQuery();
                            }

                            using (var cmd = new MySqlCommand("DELETE FROM Persons WHERE PersonId = @PersonId;", con, tx))
                            {
                                cmd.Parameters.AddWithValue("@PersonId", personId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public static int CalculateAge(DateTime dob)
        {
            var today = DateTime.Today;
            var age = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-age))
            {
                age--;
            }
            return age;
        }

        private static void AddPersonParameters(MySqlCommand cmd, Person person)
        {
            cmd.Parameters.AddWithValue("@Name", person.Name.Trim());
            cmd.Parameters.AddWithValue("@Address", person.Address.Trim());
            cmd.Parameters.AddWithValue("@StateId", person.StateId);
            cmd.Parameters.AddWithValue("@DistrictId", person.DistrictId);
            cmd.Parameters.AddWithValue("@OccupationId", person.OccupationId);
            cmd.Parameters.AddWithValue("@HasLicense", person.HasLicense);
            cmd.Parameters.AddWithValue("@LicenseNumber", string.IsNullOrWhiteSpace(person.LicenseNumber) ? (object)DBNull.Value : person.LicenseNumber.Trim());
            cmd.Parameters.AddWithValue("@DateOfBirth", person.DateOfBirth.Date);
            cmd.Parameters.AddWithValue("@Gender", person.Gender);
            cmd.Parameters.AddWithValue("@MaritalStatus", person.MaritalStatus);
            cmd.Parameters.AddWithValue("@SpouseName", string.IsNullOrWhiteSpace(person.SpouseName) ? (object)DBNull.Value : person.SpouseName.Trim());
            cmd.Parameters.AddWithValue("@ProfilePhoto", string.IsNullOrWhiteSpace(person.ProfilePhoto) ? (object)DBNull.Value : person.ProfilePhoto.Trim());
        }

        private static void InsertLanguages(MySqlConnection con, MySqlTransaction tx, int personId, IEnumerable<int> languageIds)
        {
            const string sql = "INSERT INTO PersonLanguages (PersonId, LanguageId) VALUES (@PersonId, @LanguageId);";
            foreach (var languageId in languageIds.Distinct())
            {
                using (var cmd = new MySqlCommand(sql, con, tx))
                {
                    cmd.Parameters.AddWithValue("@PersonId", personId);
                    cmd.Parameters.AddWithValue("@LanguageId", languageId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
