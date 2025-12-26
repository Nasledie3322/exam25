using Npgsql;
using NpgsqlTypes;
using System;

public class RentalService : AplicationDB_Context
{
    public void AddRental(Rental rental)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = @"insert into rentals(carid, customerid, rentdate, returndate, totalprice) 
                      values (@carid, @customerid, @rentdate, @returndate, @totalprice)";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@carid", rental.carid);
        cmd.Parameters.AddWithValue("@customerid", rental.customerid);
        cmd.Parameters.AddWithValue("@rentdate", rental.rentdate);
        cmd.Parameters.AddWithValue("@returndate", rental.returndate);
        cmd.Parameters.AddWithValue("@totalprice", rental.totalprice);
        cmd.ExecuteNonQuery();
    }

    public void GetRentals()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = $"select * from rentals";
        using var cmd = new NpgsqlCommand(query, conn);
        var res = cmd.ExecuteReader();

        while (res.Read())
        {
            Console.WriteLine($"{res["id"]}---{res["carid"]}---{res["customerid"]}---{res["rentdate"]}---{res["returndate"]}---{res["totalprice"]}");
        }
    }

    public string UpdateRentalReturnDate(int rentalId, DateTime newReturnDate)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "update rentals set returndate = @returndate where id = @id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@returndate", newReturnDate);
        cmd.Parameters.AddWithValue("@id", rentalId);

        var res = cmd.ExecuteNonQuery();
        return res == 0 ? "can't update Rental" : "Rental update successfully";
    }

    public string UpdateRentalTotalPrice(int rentalId, decimal newTotalPrice)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "update rentals set totalprice = @totalprice where id = @id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@totalprice", newTotalPrice);
        cmd.Parameters.AddWithValue("@id", rentalId);

        var res = cmd.ExecuteNonQuery();
        return res == 0 ? "can't update Rental" : "Rental update successfully";
    }

    public bool DeleteRental(int rentalId)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "delete from rentals where id = @id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@id", rentalId);

        return cmd.ExecuteNonQuery() > 0;
    }

    public void GetRentalById()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        Console.WriteLine("Enter the id of the rental you are searching for: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Rental you are searching for: ");
        var selectQuery = $"select * from rentals where id = {id}";
        using var cmd = new NpgsqlCommand(selectQuery, conn);
        var res = cmd.ExecuteReader();

        while (res.Read())
        {
            Console.WriteLine($"{res["id"]}---{res["carid"]}---{res["customerid"]}---{res["rentdate"]}---{res["returndate"]}---{res["totalprice"]}");
        }
    }
}
