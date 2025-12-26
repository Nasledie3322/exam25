using Npgsql;
using NpgsqlTypes;

public class CustomerService : AplicationDB_Context
{
   public void AddCustomer(Customer customer)
{
    using var conn = new NpgsqlConnection(connString);
    conn.Open();
    var query = @"insert into customers(fullname, phone, driverlicensenumber, isactive) values (@fullname, @phone, @driverlicensenumber, @isactive)";
    using var cmd = new NpgsqlCommand(query, conn);
    cmd.Parameters.AddWithValue("@fullname", customer.fullname);
    cmd.Parameters.AddWithValue("@phone", customer.phone);
    cmd.Parameters.AddWithValue("@driverlicensenumber", customer.driverlicensenumber);
    cmd.Parameters.AddWithValue("@isactive", customer.isactive);
    cmd.ExecuteNonQuery();
}

    public void GetCustomer()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        var query = $"select * from customers";
        var cmd =new NpgsqlCommand(query,conn);
        var res = cmd.ExecuteReader();
        while (res.Read())
        {
            System.Console.WriteLine($"{res["id"]}--{res["fullname"]}--{res["phone"]}--{res["driverlicensenumber"]}--{res["isactive"]}");
        }
    }


public string UpdateCustomerFullname(int customerId, string newFullname)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "update customers set fullname = @fullname where id = @id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@fullname", newFullname);
        cmd.Parameters.AddWithValue("@id", customerId);

        var res = cmd.ExecuteNonQuery();
        return res == 0 ? "can't update Customer" : "Customer update successfully";
    }

public string UpdateCustomerPhone(int customerId, string newPhone)
{
    using var conn = new NpgsqlConnection(connString);
    conn.Open();

    var query = "update customers set phone = @phone where id = @id";
    using var cmd = new NpgsqlCommand(query, conn);
    cmd.Parameters.AddWithValue("@phone", newPhone);
    cmd.Parameters.AddWithValue("@id", customerId);

    var res = cmd.ExecuteNonQuery();
    return res == 0 ? "can't update Customer" : "Customer update successfully";
}
public string UpdateCustomerDriverlicensenumber(int customerId, string newDriverlicensenumber)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        var query = "update customers set driverlicensenumber = @driverlicensenumber where id = @id";
        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@driverlicensenumber", newDriverlicensenumber);
        cmd.Parameters.AddWithValue("@id", customerId);

        var res = cmd.ExecuteNonQuery();
        return res == 0 ? "can't update Customer" : "Customer update successfully";
    }
public string UpdateCustomerIsactive(int customerId, bool newIsactive)
{
    using var conn = new NpgsqlConnection(connString);
    conn.Open();

    var query = "update customers set isactive = @isactive where id = @id";
    using var cmd = new NpgsqlCommand(query, conn);
    cmd.Parameters.AddWithValue("@isactive", newIsactive);
    cmd.Parameters.AddWithValue("@id", customerId);

    var res = cmd.ExecuteNonQuery();
    return res == 0 ? "can't update Customer" : "Customer update successfully";
}


   public bool DeleteCustomer(int customerId)
{
    using var conn = new NpgsqlConnection(connString);
    conn.Open();

    var query = "delete from customers where id = @id";
    using var cmd = new NpgsqlCommand(query, conn);
    cmd.Parameters.AddWithValue("@id", customerId);

    return cmd.ExecuteNonQuery() > 0;
}

public void GetCustomerById()
{
    using var conn = new NpgsqlConnection(connString);
    conn.Open();

    Console.WriteLine("Enter the id of the customer you are searching for: ");
    int id = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Customer you are searching for: ");
    var selectQuery = $"select * from customers where id = {id}";
    using var cmd = new NpgsqlCommand(selectQuery, conn);
    var res = cmd.ExecuteReader();

    while (res.Read())
    {
        Console.WriteLine($"{res["id"]}---{res["fullname"]}---{res["phone"]}---{res["driverlicensenumber"]}---{res["isactive"]}");
    }
}



}
