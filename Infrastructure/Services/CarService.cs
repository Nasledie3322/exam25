using Npgsql;
using NpgsqlTypes;

public class CarService : AplicationDB_Context
{
   public void AddCar(Car car)
{
    using var conn = new NpgsqlConnection(connString);
    conn.Open();
    var query = @"insert into cars(brand, model, year, dailyprice, isavailable) values (@brand, @model, @year, @dailyprice, @isavailable)";
    using var cmd = new NpgsqlCommand(query, conn);
    cmd.Parameters.AddWithValue("@brand", car.brand);
    cmd.Parameters.AddWithValue("@model", car.model);
    cmd.Parameters.AddWithValue("@year", car.year);
        cmd.Parameters.AddWithValue("@dailyprice", car.dailyprice);
    cmd.Parameters.AddWithValue("@isavailable", car.isavailable);
    cmd.ExecuteNonQuery();
}

    public void GetCars()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = $"select * from cars";
        var cmd =new NpgsqlCommand(query,conn);
        var res = cmd.ExecuteReader();
        while (res.Read())
        {
            System.Console.WriteLine($"{res["id"]}--{res["brand"]}--{res["model"]}--{res["year"]}--{res["dailyprice"]}--{res["isavailable"]}");
        }
    }


public string UpdateCarBrand(int carId, string newBrand)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "update cars set brand = @brand where id = @id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@brand", newBrand);
        cmd.Parameters.AddWithValue("@id", carId);

        var res = cmd.ExecuteNonQuery();
        return res == 0 ? "can't update car" : "Car update successfully";
    }

public string UpdateCarModel(int carId, string newModel)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "update cars set model = @model where id = @id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@model", newModel);
        cmd.Parameters.AddWithValue("@id", carId);

        var res = cmd.ExecuteNonQuery();
        return res == 0 ? "can't update car" : "Car update successfully";
    }


public string UpdateCarYear(int carId, int newYear)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "update cars set year = @year where id = @id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@year", newYear);
        cmd.Parameters.AddWithValue("@id", carId);

        var res = cmd.ExecuteNonQuery();
        return res == 0 ? "can't update car" : "Car update successfully";
    }

    public string UpdateCarDailyprice(int carId, int newDailyprice)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "update cars set dailyprice = @dailyprice where id = @id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@dailyprice", newDailyprice);
        cmd.Parameters.AddWithValue("@id", carId);

        var res = cmd.ExecuteNonQuery();
        return res == 0 ? "can't update car" : "Car update successfully";
    }


public string UpdateCarIsavailable(int carId, bool newIsavailable)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "update cars set isavailable = @isavailable where id = @id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@isavailable", newIsavailable);
        cmd.Parameters.AddWithValue("@id", carId);

        var res = cmd.ExecuteNonQuery();
        return res == 0 ? "can't update car" : "Car update successfully";
    }



   public bool DeleteCar(int carId)
{
    using var conn = new NpgsqlConnection(connString);
    conn.Open();

    var query = "delete from cars where id = @id";
    using var cmd = new NpgsqlCommand(query, conn);
    cmd.Parameters.AddWithValue("@id", carId);

    return cmd.ExecuteNonQuery() > 0;
}

public void GetItemById()
{
    using var conn = new NpgsqlConnection(connString);
    conn.Open();
    Console.WriteLine("Type id of item that you are searching: ");
    int a = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Item that you were searching for: ");
    var selectQuery = $"select * from cars where id = {a}";
    using var cmd = new NpgsqlCommand(selectQuery, conn);
    var res = cmd.ExecuteReader();
    while (res.Read())
    {
        Console.WriteLine($"{res["id"]}---{res["brand"]}---{res["model"]}---{res["year"]}---{res["dailyprice"]}---{res["isavailable"]}");
    }
}


}
