using System.Collections.Generic;
using MySql.Data.MySqlClient;
using PersonManagementSystem.Models;

namespace PersonManagementSystem.DAL
{
    public class MasterDAL
    {
        public List<State> GetActiveStates()
        {
            var list = new List<State>();
            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand("SELECT StateId, StateName, IsActive FROM States WHERE IsActive = 1 ORDER BY StateName;", con))
            {
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new State
                        {
                            StateId = reader.GetInt32("StateId"),
                            StateName = reader.GetString("StateName"),
                            IsActive = reader.GetBoolean("IsActive")
                        });
                    }
                }
            }
            return list;
        }

        public List<District> GetActiveDistrictsByState(int stateId)
        {
            var list = new List<District>();
            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand("SELECT DistrictId, StateId, DistrictName, IsActive FROM Districts WHERE IsActive = 1 AND StateId = @StateId ORDER BY DistrictName;", con))
            {
                cmd.Parameters.AddWithValue("@StateId", stateId);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new District
                        {
                            DistrictId = reader.GetInt32("DistrictId"),
                            StateId = reader.GetInt32("StateId"),
                            DistrictName = reader.GetString("DistrictName"),
                            IsActive = reader.GetBoolean("IsActive")
                        });
                    }
                }
            }
            return list;
        }

        public List<Language> GetActiveLanguages()
        {
            var list = new List<Language>();
            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand("SELECT LanguageId, LanguageName, IsActive FROM Languages WHERE IsActive = 1 ORDER BY LanguageName;", con))
            {
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Language
                        {
                            LanguageId = reader.GetInt32("LanguageId"),
                            LanguageName = reader.GetString("LanguageName"),
                            IsActive = reader.GetBoolean("IsActive")
                        });
                    }
                }
            }
            return list;
        }

        public List<Occupation> GetActiveOccupations()
        {
            var list = new List<Occupation>();
            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand("SELECT OccupationId, OccupationName, RequiresLicense FROM Occupations ORDER BY OccupationName;", con))
            {
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Occupation
                        {
                            OccupationId = reader.GetInt32("OccupationId"),
                            OccupationName = reader.GetString("OccupationName"),
                            RequiresLicense = reader.GetBoolean("RequiresLicense")
                        });
                    }
                }
            }
            return list;
        }

        public Occupation GetOccupationById(int occupationId)
        {
            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand("SELECT OccupationId, OccupationName, RequiresLicense FROM Occupations WHERE OccupationId = @OccupationId;", con))
            {
                cmd.Parameters.AddWithValue("@OccupationId", occupationId);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Occupation
                        {
                            OccupationId = reader.GetInt32("OccupationId"),
                            OccupationName = reader.GetString("OccupationName"),
                            RequiresLicense = reader.GetBoolean("RequiresLicense")
                        };
                    }
                }
            }

            return null;
        }

        public bool StateExists(int stateId)
        {
            return Exists("SELECT COUNT(1) FROM States WHERE StateId = @Id AND IsActive = 1;", stateId);
        }

        public bool DistrictExistsForState(int districtId, int stateId)
        {
            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand("SELECT COUNT(1) FROM Districts WHERE DistrictId = @DistrictId AND StateId = @StateId AND IsActive = 1;", con))
            {
                cmd.Parameters.AddWithValue("@DistrictId", districtId);
                cmd.Parameters.AddWithValue("@StateId", stateId);
                con.Open();
                return System.Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool LanguageExists(int languageId)
        {
            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand("SELECT COUNT(1) FROM Languages WHERE LanguageId = @LanguageId AND IsActive = 1;", con))
            {
                cmd.Parameters.AddWithValue("@LanguageId", languageId);
                con.Open();
                return System.Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool OccupationExists(int occupationId)
        {
            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand("SELECT COUNT(1) FROM Occupations WHERE OccupationId = @OccupationId;", con))
            {
                cmd.Parameters.AddWithValue("@OccupationId", occupationId);
                con.Open();
                return System.Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool OccupationRequiresLicense(int occupationId)
        {
            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand("SELECT RequiresLicense FROM Occupations WHERE OccupationId = @OccupationId;", con))
            {
                cmd.Parameters.AddWithValue("@OccupationId", occupationId);
                con.Open();
                object result = cmd.ExecuteScalar();
                return result != null && result != System.DBNull.Value && System.Convert.ToBoolean(result);
            }
        }

        private bool Exists(string sql, int id)
        {
            using (var con = Db.CreateConnection())
            using (var cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                return System.Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
    }
}
