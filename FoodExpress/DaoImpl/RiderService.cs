
using System.Data;
using Microsoft.Data.SqlClient;
using FoodExpress.Dao;
using FoodExpress.Entity;
using FoodExpress.Util;

namespace FoodExpress.DaoImpl;

public class RiderService : IRiderService
{
    public Rider GetRiderById(int riderID)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new("dbo.GetRiderById", connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@RiderID", SqlDbType.Int).Value = riderID;

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        if (!reader.Read())
            throw new KeyNotFoundException(
                $"Rider with ID {riderID} was not found.");

        return MapRider(reader);
    }

    public List<Rider> GetAllRiders()
    {
        List<Rider> riders = new();

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new("dbo.GetAllRiders", connection);

        command.CommandType = CommandType.StoredProcedure;

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
            riders.Add(MapRider(reader));

        return riders;
    }

    public List<Rider> GetAvailableRiders()
    {
        List<Rider> riders = new();

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new("dbo.GetAvailableRiders", connection);

        command.CommandType = CommandType.StoredProcedure;

        connection.Open();

        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
            riders.Add(MapRider(reader));

        return riders;
    }

    public int AddRider(Rider rider)
    {
        ArgumentNullException.ThrowIfNull(rider);

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new("dbo.AddRider", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50)
            .Value = rider.FirstName;

        command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50)
            .Value = rider.LastName;

        command.Parameters.Add("@VehicleType", SqlDbType.NVarChar, 20)
            .Value = rider.VehicleType;

        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20)
            .Value = rider.Status;

        connection.Open();

        object? result = command.ExecuteScalar();

        if (result == null || result == DBNull.Value)
            throw new InvalidOperationException(
                "Rider was added, but no RiderID was returned.");

        return Convert.ToInt32(result);
    }

    public void UpdateRider(Rider rider)
    {
        ArgumentNullException.ThrowIfNull(rider);

        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new("dbo.UpdateRider", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@RiderID", SqlDbType.Int)
            .Value = rider.RiderID;

        command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50)
            .Value = rider.FirstName;

        command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50)
            .Value = rider.LastName;

        command.Parameters.Add("@VehicleType", SqlDbType.NVarChar, 20)
            .Value = rider.VehicleType;

        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20)
            .Value = rider.Status;

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void DeleteRider(int riderID)
    {
        using SqlConnection connection = DBConnection.GetConnection();
        using SqlCommand command = new("dbo.DeleteRider", connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@RiderID", SqlDbType.Int).Value = riderID;

        connection.Open();
        command.ExecuteNonQuery();
    }

    private static Rider MapRider(SqlDataReader reader)
    {
        int statusUpdatedAtOrdinal =
            reader.GetOrdinal("StatusUpdatedAt");

        DateTime statusUpdatedAt =
            reader.IsDBNull(statusUpdatedAtOrdinal)
                ? DateTime.Now
                : reader.GetDateTime(statusUpdatedAtOrdinal);

        return new Rider(
            reader.GetInt32(reader.GetOrdinal("RiderID")),
            reader.GetString(reader.GetOrdinal("FirstName")),
            reader.GetString(reader.GetOrdinal("LastName")),
            reader.GetString(reader.GetOrdinal("VehicleType")),
            reader.GetString(reader.GetOrdinal("Status")),
            statusUpdatedAt
        );
    }
}
