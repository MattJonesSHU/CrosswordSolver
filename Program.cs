using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace CrosswordSolver
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Resize console to better fit UI
            Console.SetWindowSize(150, 40);

            //Check user file exists
            string userDetailsFile = "../../../Data/UserDetails.json";
            if (!(File.Exists(userDetailsFile)) || new FileInfo(userDetailsFile).Length == 0)
            {
                List<JsonUserDetails> newUserList = new List<JsonUserDetails>
                {
                    new JsonUserDetails
                    {
                        username = "admin",
                        passwordHash = User.HashPassword("password"),
                        userType = 0
                    }
                };

                File.WriteAllText(userDetailsFile, JsonSerializer.Serialize(newUserList, new JsonSerializerOptions { WriteIndented = true }));

                Console.Write("Users file NOT loaded. Log in with username, 'admin' and password, 'password'. \nPress any key to continue.");
                Console.ReadKey();
            }

            //Create new user object to be used thorughout the session
            User activeUser = new User();

            bool boolProgramLoop = true;

            do
            {
                Console.Clear();
                Console.CursorVisible = false;

                //Display menu and retrieve fetched selection
                string selectedMainMenuOption = Menu.displayMenu(activeUser._userActions, "Welcome to the Crossword Creator");

                switch (selectedMainMenuOption)
                {
                    case "Create":
                        CrosswordCreator.CreateCrossword();
                        break;

                    case "Edit":
                        CrosswordBrowser.LoadBrowser("edit");
                        break;

                    case "Delete":
                        CrosswordBrowser.LoadBrowser("delete");
                        break;

                    case "Play":
                        CrosswordBrowser.LoadBrowser("play");
                        break;

                    case "Register":
                        activeUser.RegisterUser();
                        break;

                    case "Log In":
                        activeUser.LoginUser();
                        break;

                    case "Edit User Role":
                        User.ChangeUserRole();
                        break;

                    case "Logout":
                        activeUser.Logout();
                        break;

                    case "Quit":
                        boolProgramLoop = false;
                        break;
                }

            } while (boolProgramLoop);

        }

    }
}
