
using Badger;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Ocsp;

public class UserService
{
    private UserRepository userRepository;
    private VerySecure verySecure;
    public UserRepository UserRepository => this.userRepository;
    public UserService([FromServices] UserRepository repo,[FromServices] VerySecure verySecure)
    {
        this.userRepository = repo;
        this.verySecure = verySecure;
    }
    public bool ContainsUser(UserEntity userEntity)
    {
        return userRepository.Query().Where(ur => ur.Email == userEntity.Email).SingleOrDefault() != null;
    }
    public async Task<UserResponse?> GetUser(int? id)
    {
        if (id == null) return null;
        var user = await userRepository.GetAsync((int)id);
        if (user != null)
        {
            return new UserResponse
            {
                Name = user.Name,
                Email = user.Email,
                Id = user.Id,
                DepartmentId = user.DepartmentId,
                Role = user.Role
            };
        }
        return null;
    }
    public static UserResponse MapUserToResponse(UserEntity userEntity)
    {
        return new UserResponse()
        {
            Name = userEntity.Name,
            Email = userEntity.Email,
            Id = userEntity.Id,
            DepartmentId = userEntity.DepartmentId,
            Role = userEntity.Role
        };
    }
    public async Task<UserResponse> CreateUser(UserRegistrationRequest request)
    {
        
        var user = userRepository.CreateAsync(
            Name: request.Name,
            Password: verySecure.HashPassword(request.Email, request.Password),
            Email: request.Email,
            role: request.Role,
            department: request.DepartmentId
            );
        var newuser = await GetUser(user.Id);
        if(newuser == null)
        {
            throw new Exception("User konnte nicht erstellt werden");
        } 
        return newuser;
    }
    public async Task<UserResponse> UpdateUser(UserUpdateRequest request, int id)
    {
        var user = await userRepository.GetAsync(id);
        if (user == null)
        {
            throw new Exception("Does not contain user");
        }
        if (request.DepartmentId != null) user.DepartmentId = request.DepartmentId;
        if (request.Name != null) user.Name = request.Name;
        string mail = request.Email ?? user.Email;
        if (request.Email != null && !await userRepository.Contains(mail)) user.Email = mail;
        if (request.Password != null) user.PW_Hash = verySecure.HashPassword(mail, request.Password);
        if (request.DepartmentId != null) user.DepartmentId = request.DepartmentId;
        if (request.Role != null) user.Role = request.Role.Value;
        var result = await userRepository.UpdateAsync(user);
        if (!result)
        {
            throw new Exception($"Could not update User: request: {request.ToString()}, User: {user.ToString()}");
        }
        return MapUserToResponse(user);
    }

    

}