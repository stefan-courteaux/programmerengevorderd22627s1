using Unions.Api.Contracts;
using Unions.Business.Model;
using Unions.Data.DataModel;

namespace Unions.Business;

public static class MappingExtensions
{
    public static UserModel AsModel(this UserRequestContract request)
    {
        return new UserModel()
        {
            Email = request.Email,
            Name = request.Name
        };
    }
    
    public static UserModel AsModel(this UserDataModel dataModel)
    {
        return new UserModel()
        {
            Email = dataModel.Email,
            Name = dataModel.Name,
            Id = dataModel.Id
        };
    }
    
    public static UserResponseContract AsResponseContract(this UserModel model)
    {
        return new UserResponseContract
        (
            Email: model.Email,
            Name: model.Name,
            Id: model.Id
        );
    }
}