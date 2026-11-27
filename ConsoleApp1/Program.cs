using Npgsql;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
//dotnet add package Npgsql

var connString = "Host=localhost;Port=5433;Username=postgres;Password=postgres;Database=postgres";

await using var conn = new NpgsqlConnection(connString);
await conn.OpenAsync();

await using var cmd = new NpgsqlCommand("SELECT version()", conn);
var version = await cmd.ExecuteScalarAsync();

Console.WriteLine($"Verbunden mit: {version}");

await using var personCmd = new NpgsqlCommand("SELECT * FROM public.person", conn);
await using var reader = await personCmd.ExecuteReaderAsync();

var header = string.Join(" | ", Enumerable.Range(0, reader.FieldCount).Select(reader.GetName));
Console.WriteLine();
Console.WriteLine(header);
Console.WriteLine(new string('-', header.Length));

while (await reader.ReadAsync())
{
    var values = Enumerable.Range(0, reader.FieldCount)
        .Select(i => reader.IsDBNull(i) ? "NULL" : reader.GetValue(i).ToString());
    Console.WriteLine(string.Join(" | ", values));
}