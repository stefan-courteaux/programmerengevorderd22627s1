using Unions.Api.Contracts;
using Unions.Business.Model;
using Unions.Data;

namespace Unions.Business.WithUnions;

//  Methodes gooien nooit iets voor verwachte uitkomsten (ideale of alternate flows). Ze geven een union case terug.
public class UnionUserService(UserRepository repository)
{
    public IEnumerable<UserResponseContract> GetAll()
    {
        return repository.GetAll().Select(dm => dm.AsModel().AsResponseContract());
    }

    public GetUserResult GetById(int id)
    {
        return repository.GetById(id) is { } userDataModel
            ? userDataModel.AsModel().AsResponseContract()
            : new NotFound(id);
    }

    public CreateUserResult Create(UserRequestContract request)
    {
        var model = request.AsModel();
        
        if (Validate(model) is { } validationFailed)
            return validationFailed;

        if (repository.EmailExists(request.Email))
            return new DuplicateEmail(request.Email);

        return repository.Add(request.Name, request.Email).AsModel().AsResponseContract();
    }

    public UpdateUserResult Update(int id, UserRequestContract request)
    {
        if (repository.GetById(id) is not { } existing)
            return new NotFound(id);

        var model = request.AsModel();
        
        if (Validate(model) is { } validationFailed)
            return validationFailed;

        if (repository.EmailExists(request.Email, excludeId: id))
            return new DuplicateEmail(request.Email);

        var updated = existing with { Name = request.Name, Email = request.Email };
        repository.Update(updated);
        return updated.AsModel().AsResponseContract();
    }

    public DeleteUserResult Delete(int id)
    {
        return repository.Delete(id)
            ? new Deleted(id)
            : new NotFound(id);
    }

    // Geeft null terug als de request geldig is.
    private static ValidationFailed? Validate(UserModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
            return new ValidationFailed("Name is required.");

        if (string.IsNullOrWhiteSpace(model.Email) || !model.Email.Contains('@'))
            return new ValidationFailed("A valid email is required.");

        return null;
    }
}
