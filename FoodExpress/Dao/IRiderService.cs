
using FoodExpress.Entity;

namespace FoodExpress.Dao;

public interface IRiderService
{
    Rider GetRiderById(int riderID);
    List<Rider> GetAllRiders();
    List<Rider> GetAvailableRiders();
    int AddRider(Rider rider);
    void UpdateRider(Rider rider);
    void DeleteRider(int riderID);
}
