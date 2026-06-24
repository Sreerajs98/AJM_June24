using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AJM.Extended.Utils
{
    class JsonReader
    {
        public static void ReadJson(string filePath)
        {
            //string filePath = "config.json";

            // Read the JSON file
            string jsonContent = File.ReadAllText(filePath);

            try
            {
                // Parse the JSON content
                JObject jsonObj = JObject.Parse(jsonContent);

                // Update the value of "UserName" to "saa"
                jsonObj["UserName"] = "saa";

                // Serialize the updated JSON back to a string
                string updatedJson = jsonObj.ToString();

                // Write the updated JSON back to the file
                File.WriteAllText(filePath, updatedJson);

                Console.WriteLine("Updated JSON:");
                Console.WriteLine(updatedJson);
            }
            catch (JsonReaderException ex)
            {
                Console.WriteLine("Error reading JSON: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
    }
}
