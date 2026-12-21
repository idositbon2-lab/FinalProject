using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui.Storage;
using SQLite;

namespace FindField;

public static class Constants
{
    public const string DatabaseFilename = "FindField.db3";

    public const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |
        SQLiteOpenFlags.Create |
        SQLiteOpenFlags.SharedCache;

    public static string DatabasePath =>
        System.IO.Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}
