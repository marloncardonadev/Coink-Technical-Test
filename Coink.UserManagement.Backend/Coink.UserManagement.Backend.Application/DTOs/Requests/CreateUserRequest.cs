namespace Coink.UserManagement.Backend.Application.DTOs.Requests;

public class CreateUserRequest
{
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }

    public int CountryId { get; set; }
    public int DepartmentId { get; set; }
    public int MunicipalityId { get; set; }
}
