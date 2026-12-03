using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading;
using System.Security.Cryptography;
using System.Text.Json;
using CrosswordSolver;

namespace CrosswordSolver
{
    // Tracks the active account and the menu options available to that user
    internal class User
    {
        private string _username { get; set; }
        private int _userType { get; set; }
        public List<List<string>> _userActions { get; set; }
          
        // A user is initiated as a guest with limited actions
        public User()
        {
            _userType = -1;
            _userActions = new List<List<string>>
            {
                new List<string> { "Account >", "Log In", "Register" },
                new List<string> { "Quit" }
            };
        }


        // Creates an account after checking username uniqueness and password length
        public void RegisterUser()
        {
            Console.CursorVisible = true;

            int cursorX;
            int cursorY;

            string usernameInput;
            string passwordInput;

            bool uniqueUsername;
            do
            {
                Console.Clear();

                cursorX = 5;
                cursorY = 3;

                Console.SetCursorPosition(cursorX, cursorY);
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("Register Account");
                Console.ResetColor();

                cursorY += 3;
                usernameInput = UtilityFunctions.GetRequiredInput("Enter Username: ", cursorX, cursorY);

                // Searches to see if username already exists
                if (UserRepository.FindUser(usernameInput) != null)
                {
                    uniqueUsername = false;
                    UtilityFunctions.WriteErrorMessage("Username already taken!", cursorX, cursorY);
                }
                else
                {
                    uniqueUsername = true;
                }
                    
            } while (!uniqueUsername);

            bool validPassword;
            cursorY += 2;
            do
            {
                passwordInput = HiddenPasswordInput(cursorX, cursorY);

                // Ensure password meets minimum length requirements
                if (passwordInput.Length < 6)
                {
                    validPassword = false;
                    UtilityFunctions.WriteErrorMessage("Password must be at least 6 characters!", cursorX, cursorY);
                }
                else
                {
                    validPassword = true;
                }

            } while (!validPassword);

            Console.Clear();
            cursorY = 3;
            Console.SetCursorPosition(cursorX, cursorY);
            // Attempt to add user to file
            try
            {
                string hashedPassword = HashPassword(passwordInput);

                UserRepository.AddUser(usernameInput, hashedPassword);

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Registration success! Please now log in.");
                Thread.Sleep(3000);

                LoginUser();
            }
            // Stops the program crashing if an exception occurs, displays error details
            catch (Exception e)
            {
                UtilityFunctions.WriteErrorMessage($"There was an error saving your details: \n{e}", cursorX, cursorY);
                Thread.Sleep(4000);
            }

        }


        // Authenticates an account and updates the available menu for its role
        public void LoginUser()
        {

            int cursorX = 5;
            int cursorY = 3;
            Console.CursorVisible = true;

            string usernameInput;
            string passwordInput;
            JsonUserDetails fetchedUserDetails = null;

            Console.Clear();

            Console.SetCursorPosition(cursorX, cursorY);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Login to your Account");
            Console.ResetColor();

            cursorY += 3;
            usernameInput = UtilityFunctions.GetRequiredInput("Enter Username: ", cursorX, cursorY);

            // Search for account and map to variable if found
            fetchedUserDetails = UserRepository.FindUser(usernameInput);
            if (fetchedUserDetails == null)
            {
                UtilityFunctions.WriteErrorMessage("User not found!", cursorX, cursorY);
                return;
            }


            bool passwordMatches = false;
            int incorrectAttempts = 0;
            cursorY += 2;
            do
            {
                passwordInput = HiddenPasswordInput(cursorX, cursorY);

                // Check if the password bound to the username matches the user input
                if (fetchedUserDetails.passwordHash != HashPassword(passwordInput))
                {
                    incorrectAttempts++;
                    // If the attempt limit is reached, don't allow any more inputs
                    if (incorrectAttempts == 3)
                    {
                        UtilityFunctions.WriteErrorMessage("Too many incorrect attempts! Returning to main menu...", cursorX, cursorY);
                        return;
                    }

                    UtilityFunctions.WriteErrorMessage("Incorrect password entered. Please try again.", cursorX, cursorY);
                }
                else
                {
                    passwordMatches = true;
                }

            } while (!passwordMatches);


            Console.Clear();
            Console.SetCursorPosition(5, 3);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Logging you in...");

            // Allocate fetched user details to user object
            _username = fetchedUserDetails.username;
            _userType = fetchedUserDetails.userType;

            // Change menu actions based on role
            if (_userType == 0)
            {
                _userActions = new List<List<string>>
                {
                    new List<string> {"Manage Crosswords >", "Create", "Edit", "Delete"},
                    new List<string> {"Play"},
                    new List<string> {$"Account: {_username} >", "Edit User Role", "Logout"},
                    new List<string> {"Quit"}
                };
            }
            else if (_userType == 1)
            {
                _userActions = new List<List<string>>
                {
                    new List<string> {"Play"},
                    new List<string> {$"Account: {_username} >", "Logout"},
                    new List<string> {"Quit"}
                };
            }

            Thread.Sleep(2000);

            Console.ResetColor();

        }

        // Hashes a password to compare with the stored account value.
        public static string HashPassword(string password)
        {
            using (var sha256 = new SHA256Managed())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashedBytes = sha256.ComputeHash(passwordBytes);
                return Convert.ToBase64String(hashedBytes);
            }
        }

        // Restores the guest identity and its limited menu options.
        public void Logout()
        {
            _username = "guest";
            _userType = -1;
            _userActions = new List<List<string>>
            {
                new List<string> { "Account >", "Log In", "Register" },
                new List<string> { "Quit" }
            };
        }

        // Looks up an account and assigns it the selected player or admin role.
        static public void ChangeUserRole()
        {
            string usernameInput;
            JsonUserDetails fetchedUserDetails = null;

            int cursorX = 5;
            int cursorY = 3;

            List<string> usernameList = UserRepository.GetAllUsernames();

            List<List<string>> usernameMenuList = new List<List<string>>();
            foreach (string username in usernameList)
            {
                usernameMenuList.Add(new List<string> { username });
            }

            usernameInput = Menu.displayMenu(usernameMenuList, "Select User to Edit");

            // Ensure admin role cannot be changed
            if (usernameInput == "admin")
            {
                Console.Clear();
                UtilityFunctions.WriteErrorMessage("Cannot change role for 'admin'! Must always be admin.", 5, 2);
                return;
            }

            // Find user from input
            fetchedUserDetails = UserRepository.FindUser(usernameInput);

            // Admin selects role
            string selectedMenuChoice = Menu.displayMenu(new List<List<string>> { new List<string> { "Player", "Admin" } }, $"Set user role for {fetchedUserDetails.username}");

            // User's role is updated
            UserRepository.UpdateUserRole(usernameInput, selectedMenuChoice);

            Console.Clear();
            Console.SetCursorPosition(5, 3);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"User {usernameInput}'s role has been set to '{selectedMenuChoice}'");
            Thread.Sleep(2500);

        }

        // Reads a password without displaying its characters in the console
        private string HiddenPasswordInput(int cursorX, int cursorY)
        {
            Console.SetCursorPosition(cursorX, cursorY);
            Console.Write(new string(' ', Math.Max(0, Console.WindowWidth - cursorX)));
            Console.SetCursorPosition(cursorX, cursorY);
            Console.Write("Enter Password: ");

            string passwordInput = "";
            ConsoleKey pressedKey;
            do
            {
                var pressedKeyInfo = Console.ReadKey(true);
                pressedKey = pressedKeyInfo.Key;

                // Backspace edits the stored password and updates the console to match
                if (pressedKey == ConsoleKey.Backspace && passwordInput.Length > 0)
                {
                    Console.Write("\b \b");
                    passwordInput = passwordInput.Remove(passwordInput.Length - 1);
                }
                else if (!char.IsControl(pressedKeyInfo.KeyChar))
                {
                    // Display a mask character instead of the typed password character, and update input string
                    Console.Write("*");
                    passwordInput += pressedKeyInfo.KeyChar;
                }
            } while (pressedKey != ConsoleKey.Enter);

            return passwordInput;
        }

    }
}
