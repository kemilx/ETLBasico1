using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Globalization;
using System.Linq;
using CsvHelper;
using CsvHelper.Configuration;
using ETLbasico.Models; 

class Program
{
    static void Main()
    {
        string dataPath = @"C:\Users\kemil\source\repos\ETLbasico\ETLbasico\data";

        string connString = "Server=localhost;Database=etl_ventas;Trusted_Connection=True;";
        using var conn = new SqlConnection(connString);
        conn.Open();

       
        new SqlCommand("DELETE FROM DetalleOrden;", conn).ExecuteNonQuery();
        new SqlCommand("DELETE FROM Ordenes;", conn).ExecuteNonQuery();
        new SqlCommand("DELETE FROM Productos;", conn).ExecuteNonQuery();
        new SqlCommand("DELETE FROM Clientes;", conn).ExecuteNonQuery();

       
        Console.WriteLine("Procesando clientes...");
        var clientes = LeerCsv<Cliente>(Path.Combine(dataPath, "customers.csv"))
            .Where(c => c.CustomerID > 0 && !string.IsNullOrWhiteSpace(c.FirstName) && !string.IsNullOrWhiteSpace(c.LastName))
            .GroupBy(c => c.CustomerID).Select(g => g.First()).ToList(); // elimina duplicados por PK

        foreach (var c in clientes)
        {
            using var cmd = new SqlCommand(
                "INSERT INTO Clientes (CustomerID, FirstName, LastName, Email, Phone, City, Country) VALUES (@id, @fname, @lname, @email, @phone, @city, @country)", conn);
            cmd.Parameters.AddWithValue("@id", c.CustomerID);
            cmd.Parameters.AddWithValue("@fname", NormalizaTexto(c.FirstName));
            cmd.Parameters.AddWithValue("@lname", NormalizaTexto(c.LastName));
            cmd.Parameters.AddWithValue("@email", c.Email ?? "");
            cmd.Parameters.AddWithValue("@phone", c.Phone ?? "");
            cmd.Parameters.AddWithValue("@city", NormalizaTexto(c.City));
            cmd.Parameters.AddWithValue("@country", NormalizaTexto(c.Country));
            cmd.ExecuteNonQuery();
        }
        Console.WriteLine($"Clientes cargados: {clientes.Count}");

        
        Console.WriteLine("Procesando productos...");
        var productos = LeerCsv<Producto>(Path.Combine(dataPath, "productos.csv"))
            .Where(p => p.ProductID > 0 && !string.IsNullOrWhiteSpace(p.ProductName))
            .GroupBy(p => p.ProductID).Select(g => g.First()).ToList();

        foreach (var p in productos)
        {
            using var cmd = new SqlCommand(
                "INSERT INTO Productos (ProductID, ProductName, Category, Price, Stock) VALUES (@id, @name, @cat, @price, @stock)", conn);
            cmd.Parameters.AddWithValue("@id", p.ProductID);
            cmd.Parameters.AddWithValue("@name", NormalizaTexto(p.ProductName));
            cmd.Parameters.AddWithValue("@cat", NormalizaTexto(p.Category));
            cmd.Parameters.AddWithValue("@price", p.Price);
            cmd.Parameters.AddWithValue("@stock", p.Stock);
            cmd.ExecuteNonQuery();
        }
        Console.WriteLine($"Productos cargados: {productos.Count}");

  
        Console.WriteLine("Procesando ordenes...");
        var ordenes = LeerCsv<Orden>(Path.Combine(dataPath, "orders.csv"))
            .Where(o => o.OrderID > 0 && o.CustomerID > 0 && o.OrderDate != DateTime.MinValue)
            .GroupBy(o => o.OrderID).Select(g => g.First()).ToList();

        foreach (var o in ordenes)
        {
            using var cmd = new SqlCommand(
                "INSERT INTO Ordenes (OrderID, CustomerID, OrderDate, Status) VALUES (@id, @cid, @date, @status)", conn);
            cmd.Parameters.AddWithValue("@id", o.OrderID);
            cmd.Parameters.AddWithValue("@cid", o.CustomerID);
            cmd.Parameters.AddWithValue("@date", o.OrderDate);
            cmd.Parameters.AddWithValue("@status", NormalizaTexto(o.Status));
            cmd.ExecuteNonQuery();
        }
        Console.WriteLine($"Ordenes cargadas: {ordenes.Count}");

    
        Console.WriteLine("Procesando detalles...");
        var detalles = LeerCsv<Detalle>(Path.Combine(dataPath, "order_details.csv"))
            .Where(d => d.OrderID > 0 && d.ProductID > 0)
            .GroupBy(d => new { d.OrderID, d.ProductID }).Select(g => g.First()).ToList();

        foreach (var d in detalles)
        {
            using var cmd = new SqlCommand(
                "INSERT INTO DetalleOrden (OrderID, ProductID, Quantity, TotalPrice) VALUES (@oid, @pid, @qty, @total)", conn);
            cmd.Parameters.AddWithValue("@oid", d.OrderID);
            cmd.Parameters.AddWithValue("@pid", d.ProductID);
            cmd.Parameters.AddWithValue("@qty", d.Quantity);
            cmd.Parameters.AddWithValue("@total", d.TotalPrice);
            cmd.ExecuteNonQuery();
        }
        Console.WriteLine($"Detalles cargados: {detalles.Count}");

       
        Console.WriteLine("\nSELECT TOP 5 Clientes:");
        MostrarDatos("SELECT TOP 5 * FROM Clientes;", conn);

        Console.WriteLine("\nSELECT TOP 5 Productos:");
        MostrarDatos("SELECT TOP 5 * FROM Productos;", conn);

        Console.WriteLine("\nSELECT TOP 5 Ordenes:");
        MostrarDatos("SELECT TOP 5 * FROM Ordenes;", conn);

        Console.WriteLine("\nSELECT TOP 5 DetalleOrden:");
        MostrarDatos("SELECT TOP 5 * FROM DetalleOrden;", conn);

        conn.Close();
        Console.WriteLine("\nETL finalizado.");
    }

    static List<T> LeerCsv<T>(string path)
    {
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture));
        return new List<T>(csv.GetRecords<T>());
    }

    static string NormalizaTexto(string txt)
    {
        if (string.IsNullOrWhiteSpace(txt)) return "";
        return txt.Trim().ToUpperInvariant();
    }

    static void MostrarDatos(string sql, SqlConnection conn)
    {
        using var cmd = new SqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        var colCount = reader.FieldCount;
        while (reader.Read())
        {
            for (int i = 0; i < colCount; i++)
            {
                Console.Write($"{reader.GetName(i)}: {reader.GetValue(i)} | ");
            }
            Console.WriteLine();
        }
    }
}