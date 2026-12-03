using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrosswordSolver
{

    internal class CrosswordBrowser
    {

        // Filters unpublished crosswords for editing/deletion and opens the selection
        static public void LoadBrowser(string browserType)
        {
            List<List<string>> menuOptions = new List<List<string>>();
            string selectedCrosswordName;
            Crossword selectedCrosswordObject;

            foreach (string crosswordName in CrosswordRepository.GetAllCrosswordNames())
            {
                // Only show unpublished crosswords in the edit/delete browser, so only admins can see them
                if (!(CrosswordRepository.LoadCrossword(crosswordName).published))
                {
                    if (browserType == "edit" || browserType == "delete")
                    {
                        menuOptions.Add(new List<string> { crosswordName });
                    }
                }
                else
                {
                    menuOptions.Add(new List<string> { crosswordName });
                }
            }

            // Show error if there are no crosswords in the list
            if (menuOptions.Count == 0)
            {
                Console.Clear();
                Console.SetCursorPosition(5, 2);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("No crosswords available!");
                Console.ResetColor();

                Thread.Sleep(2000);
            }
            // Display menu list of available crosswords
            else
            {
                selectedCrosswordName = Menu.displayMenu(menuOptions, "Select Crossword");
                selectedCrosswordObject = CrosswordRepository.LoadCrossword(selectedCrosswordName);

                if (browserType == "edit")
                {
                    new CrosswordEditor(selectedCrosswordObject);
                }
                else if (browserType == "play")
                {
                    new CrosswordPlayer(selectedCrosswordObject);
                }
                else if (browserType == "delete")
                {
                    string confirmDelete = Menu.displayMenu(new List<List<string>> { new List<string> { "Yes" }, new List<string> { "No" } }, $"Are you sure you want to delete {selectedCrosswordName}?");

                    if (confirmDelete == "Yes")
                    {
                        CrosswordRepository.DeleteCrossword(selectedCrosswordName);
                    }
                }
            }

        }

    }
}
