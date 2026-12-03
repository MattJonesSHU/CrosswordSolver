using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CrosswordSolver
{
    // Reads and writes crossword JSON files in the crossword data directory
    internal class CrosswordRepository
    {

        private static string crosswordFolderPath = "../../../Data/Crosswords/";

        // Loads and deserializes the crossword with the supplied name
        static public Crossword LoadCrossword(string crosswordName)
        {
            string crosswordFilePath = crosswordFolderPath + crosswordName + ".json";

            string jsonString = File.ReadAllText(crosswordFilePath);
            Crossword fetchedCrossword = JsonSerializer.Deserialize<Crossword>(jsonString);

            return fetchedCrossword;
        }

        // Serializes a crossword with indentation for readable JSON storage
        static public void SaveCrossword(Crossword crossword)
        {
            string crosswordFilePath = crosswordFolderPath + crossword.crosswordName + ".json";

            File.WriteAllText(crosswordFilePath, JsonSerializer.Serialize(crossword, new JsonSerializerOptions { WriteIndented = true }));
        }

        // Removes the JSON file for the named crossword
        static public void DeleteCrossword(string crosswordName)
        {
            string crosswordFilePath = crosswordFolderPath + crosswordName + ".json";
            File.Delete(crosswordFilePath);
        }

        // Returns crossword names  from the JSON files in the crosswords directory
        static public List<string> GetAllCrosswordNames()
        {
            FileInfo[] fileArray = new DirectoryInfo(crosswordFolderPath).GetFiles("*.json");

            List<string> crosswordNameList = new List<string>();
            foreach (FileInfo file in fileArray)
            {
                crosswordNameList.Add((file.Name).Replace(".json", ""));
            }

            return crosswordNameList;
        }

    }
}
