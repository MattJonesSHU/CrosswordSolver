using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CrosswordSolver
{
    // Loads and persists user account records in the JSON user database
    internal class UserRepository
    {
        private static string userDetailsFile = "../../../Data/UserDetails.json";

        // Finds and returns the first account with the requested username if found
        static public JsonUserDetails FindUser(string username)
        {
            string jsonString = File.ReadAllText(userDetailsFile);
            List<JsonUserDetails> users = JsonSerializer.Deserialize<List<JsonUserDetails>>(jsonString);

            return users.FirstOrDefault(user => user.username == username);
        }

        // Adds a new player account
        static public void AddUser(string username, string hashedPassword)
        {
            string jsonData = File.ReadAllText(userDetailsFile);
            List<JsonUserDetails> users = JsonSerializer.Deserialize<List<JsonUserDetails>>(jsonData);
            JsonUserDetails UserToAdd = new JsonUserDetails
            {
                username = username,
                passwordHash = hashedPassword,
                userType = 1
            };
            users.Add(UserToAdd);


            File.WriteAllText(userDetailsFile, JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true }));
        }

        // Updates a user's stored role based on the selected role name
        static public void UpdateUserRole(string username, string newRole)
        {
            string jsonString = File.ReadAllText(userDetailsFile);
            List<JsonUserDetails> users = JsonSerializer.Deserialize<List<JsonUserDetails>>(jsonString);

            JsonUserDetails userToUpdate = users.FirstOrDefault(user => user.username == username);

            switch (newRole)
            {
                case "Player":
                    userToUpdate.userType = 1;
                    break;
                case "Admin":
                    userToUpdate.userType = 0;
                    break;
            }

            jsonString = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(userDetailsFile, jsonString);
        }

        static public List<String> GetAllUsernames()
        {
            string jsonString = File.ReadAllText(userDetailsFile);
            List<JsonUserDetails> users = JsonSerializer.Deserialize<List<JsonUserDetails>>(jsonString);

            List<string> usernameList = new List<string>();
            foreach (JsonUserDetails user in users)
            {
                usernameList.Add(user.username);
            }

            return usernameList;
        }
    }

}
