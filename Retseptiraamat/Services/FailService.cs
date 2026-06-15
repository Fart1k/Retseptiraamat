using Retseptiraamat.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Retseptiraamat.Services
{
    public static class FailService
    {
        private static string failPath = Path.Combine(FileSystem.AppDataDirectory, "retseptid.txt");

        public static void Save(Retsept r)
        {
            string row = $"{r.Name};{r.Category};{r.ImageUrl}";
            File.AppendAllText(failPath, row + Environment.NewLine);
        }

        public static List<Retsept> Read()
        {
            var list = new List<Retsept>();

            if (!File.Exists(failPath)) return list;

            var rows = File.ReadAllLines(failPath);

            foreach (var row in rows)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(row)) continue;

                    var parts = row.Split(';');

                    if (parts.Length >= 3)
                    {
                        list.Add(new Retsept
                        {
                            Name = parts[0],
                            Category = parts[1],
                            ImageUrl = parts[2],
                        });
                    }
                }
                catch(Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            return list;
                
        }

        public static void SaveAll(List<Retsept> list)
        {
            string failPath = Path.Combine(FileSystem.AppDataDirectory, "retseptid.txt");

            var lines = list.Select(r => $"{r.Name};{r.Category};{r.ImageUrl}");

            File.WriteAllLines(failPath, lines);
        }
    }
}
