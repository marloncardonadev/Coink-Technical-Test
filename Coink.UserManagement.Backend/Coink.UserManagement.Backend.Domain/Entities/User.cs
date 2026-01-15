namespace Coink.UserManagement.Backend.Domain.Entities;

public class User
{
    public string Name { get; }
    public string Phone { get; }
    public string Address { get; }

    public int CountryId { get; }
    public int DepartmentId { get; }
    public int MunicipalityId { get; }

    public User(
        string name,
        string phone,
        string address,
        int countryId,
        int departmentId,
        int municipalityId)
    {
        Name = name;
        Phone = phone;
        Address = address;
        CountryId = countryId;
        DepartmentId = departmentId;
        MunicipalityId = municipalityId;
    }
}
