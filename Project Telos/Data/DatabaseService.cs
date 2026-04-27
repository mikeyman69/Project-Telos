using System;
using System.IO;

namespace Project_Telos.Data
{
    // Simple singleton provider so every page uses the same GoalItemDatabase instance
    internal static class DatabaseService
    {
        static readonly Lazy<GoalItemDatabase> MainDatabase = new(() =>
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "goals.db3");
            return new GoalItemDatabase(dbPath);
        });

        public static GoalItemDatabase Database => MainDatabase.Value;
    }
}