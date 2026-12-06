using Unions.Api.Contracts;
using Unions.Business.Model;
using Unions.Data;

namespace Unions.Business.WithExceptions;

// Methodes geven de happy-path-waarde terug, en gooien een exception voor al de rest.
public class ExceptionUserService(UserRepository repository)
{
    public IEnumerable<UserResponseContract> GetAll()
    {
        return repository.GetAll().Select(dm => dm.AsModel().AsResponseContract());
    }

    public UserResponseContract GetById(int id)
    {
        return repository.GetById(id)?.AsModel().AsResponseContract() ?? throw new UserNotFoundException(id);
    }

    public UserResponseContract Create(UserRequestContract request)
    {
        var model =  request.AsModel();
        Validate(model);

        if (repository.EmailExists(request.Email))
            throw new DuplicateEmailException(request.Email);

        return repository.Add(request.Name, request.Email).AsModel().AsResponseContract();
    }
    
    public UserResponseContract Update(int id, UserRequestContract request)
    {
        var existing = repository.GetById(id) ?? throw new UserNotFoundException(id);
        
        var model = request.AsModel();
        Validate(model);

        if (repository.EmailExists(request.Email, excludeId: id))
            throw new DuplicateEmailException(request.Email);

        var updated = existing with { Name = model.Name, Email = model.Email };
        repository.Update(updated);
        return updated.AsModel().AsResponseContract();
    }

    public void Delete(int id)
    {
        if (!repository.Delete(id))
            throw new UserNotFoundException(id);
    }

    private static void Validate(UserModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
            throw new UserValidationException("Name is required.");

        if (string.IsNullOrWhiteSpace(model.Email) || !model.Email.Contains('@'))
            throw new UserValidationException("A valid email is required.");
    }
}
