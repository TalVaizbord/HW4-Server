using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using HW2.Models;

namespace HW2.DAL
{
    public class DBservices
    {
        private string connectionString;
        public DBservices()
        {
            var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            connectionString = config.GetConnectionString("RuppinDB");
        }

        public SqlConnection Connect()
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            return con;
        }

        public int InsertUser(User user)
        {
            using (SqlConnection con = Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", user.Name1);
                cmd.Parameters.AddWithValue("@Email", user.Email1);
                cmd.Parameters.AddWithValue("@Password", user.Password1);
                cmd.Parameters.AddWithValue("@Active", user.Active1);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public User GetUserByEmail(string email)
        {
            using (SqlConnection con = Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_GetUserByEmail", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", email);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            Id1 = (int)reader["Id"],
                            Name1 = reader["Name"]?.ToString() ?? "",
                            Email1 = reader["Email"]?.ToString() ?? "",
                            Password1 = reader["Password"]?.ToString() ?? "",
                            Active1 = (bool)reader["Active"]
                        };
                    }
                }
            }
            return null;
        }

        public bool UpdateUserProfile(int id, string name, string password)
        {
            using (SqlConnection con = Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateUserProfile", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Password", password);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Game> GetAllGames()
        {
            List<Game> games = new List<Game>();
            using (SqlConnection con = Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllGames", con);
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        games.Add(new Game
                        {
                            Id1 = (int)reader["Id"],
                            Name1 = reader["Name"]?.ToString() ?? "",
                            SteamUrl1 = reader["SteamUrl"]?.ToString() ?? "",
                            Image1 = reader["Image"]?.ToString() ?? "",
                            ReleaseDate1 = reader["ReleaseDate"]?.ToString() ?? "",
                            ReviewSummary1 = reader["ReviewSummary"]?.ToString() ?? "",
                            Price1 = (int)reader["Price"],
                            Windows1 = (bool)reader["Windows"],
                            Mac1 = (bool)reader["Mac"],
                            Linux1 = (bool)reader["Linux"]
                        });
                    }
                }
            }
            return games;
        }

        public bool InsertGame(Game g)
        {
            using (SqlConnection con = Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertGame", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", g.Id1);
                cmd.Parameters.AddWithValue("@Name", g.Name1 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SteamUrl", g.SteamUrl1 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Image", g.Image1 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ReleaseDate", g.ReleaseDate1 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ReviewSummary", g.ReviewSummary1 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", g.Price1);
                cmd.Parameters.AddWithValue("@Windows", g.Windows1);
                cmd.Parameters.AddWithValue("@Mac", g.Mac1);
                cmd.Parameters.AddWithValue("@Linux", g.Linux1);
                cmd.Parameters.AddWithValue("@Tags", g.Tags1 != null ? string.Join(",", g.Tags1) : "");
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateGame(int id, Game g)
        {
            using (SqlConnection con = Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateGame", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", g.Name1 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SteamUrl", g.SteamUrl1 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Image", g.Image1 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ReleaseDate", g.ReleaseDate1 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ReviewSummary", g.ReviewSummary1 ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", g.Price1);
                cmd.Parameters.AddWithValue("@Windows", g.Windows1);
                cmd.Parameters.AddWithValue("@Mac", g.Mac1);
                cmd.Parameters.AddWithValue("@Linux", g.Linux1);
                cmd.Parameters.AddWithValue("@Tags", g.Tags1 != null ? string.Join(",", g.Tags1) : "");
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteGame(int id)
        {
            using (SqlConnection con = Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteGame", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Game> GetUserGames(int userId)
        {
            List<Game> games = new List<Game>();
            using (SqlConnection con = Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_GetUserGames", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        games.Add(new Game
                        {
                            Id1 = (int)reader["Id"],
                            Name1 = reader["Name"]?.ToString() ?? "",
                            SteamUrl1 = reader["SteamUrl"]?.ToString() ?? "",
                            Image1 = reader["Image"]?.ToString() ?? "",
                            ReleaseDate1 = reader["ReleaseDate"]?.ToString() ?? "",
                            ReviewSummary1 = reader["ReviewSummary"]?.ToString() ?? "",
                            Price1 = (int)reader["Price"],
                            Windows1 = (bool)reader["Windows"],
                            Mac1 = (bool)reader["Mac"],
                            Linux1 = (bool)reader["Linux"]
                        });
                    }
                }
            }
            return games;
        }

        public bool AddGameToUserCollection(int userId, int gameId)
        {
            using (SqlConnection con = Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_AddGameToUserCollection", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@GameId", gameId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteGameFromUser(int userId, int gameId)
        {
            using (SqlConnection con = Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteGameFromUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@GameId", gameId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<string> GetAllDistinctTags()
        {
            List<string> tags = new List<string>();
            using (SqlConnection con = Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllDistinctTags", con);
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) tags.Add(reader["TagName"]?.ToString() ?? "");
                }
            }
            return tags;
        }

        public List<Game> GetGamesByTags(string tags)
        {
            List<Game> games = new List<Game>();
            using (SqlConnection con = Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_GetGamesByTags", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@tags", tags ?? (object)DBNull.Value);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        games.Add(new Game
                        {
                            Id1 = (int)reader["Id"],
                            Name1 = reader["Name"]?.ToString() ?? "",
                            SteamUrl1 = reader["SteamUrl"]?.ToString() ?? "",
                            Image1 = reader["Image"]?.ToString() ?? "",
                            ReleaseDate1 = reader["ReleaseDate"]?.ToString() ?? "",
                            ReviewSummary1 = reader["ReviewSummary"]?.ToString() ?? "",
                            Price1 = (int)reader["Price"],
                            Windows1 = (bool)reader["Windows"],
                            Mac1 = (bool)reader["Mac"],
                            Linux1 = (bool)reader["Linux"]
                        });
                    }
                }
            }
            return games;
        }

        public List<Game> GetRecommendedGames(int userId)
        {
            List<Game> games = new List<Game>();
            using (SqlConnection con = Connect())
            {
                SqlCommand cmd = new SqlCommand("sp_GetRecommendedGames", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        games.Add(new Game
                        {
                            Id1 = (int)reader["Id"],
                            Name1 = reader["Name"]?.ToString() ?? "",
                            SteamUrl1 = reader["SteamUrl"]?.ToString() ?? "",
                            Image1 = reader["Image"]?.ToString() ?? "",
                            ReleaseDate1 = reader["ReleaseDate"]?.ToString() ?? "",
                            ReviewSummary1 = reader["ReviewSummary"]?.ToString() ?? "",
                            Price1 = (int)reader["Price"],
                            Windows1 = (bool)reader["Windows"],
                            Mac1 = (bool)reader["Mac"],
                            Linux1 = (bool)reader["Linux"]
                        });
                    }
                }
            }
            return games;
        }
    }
}