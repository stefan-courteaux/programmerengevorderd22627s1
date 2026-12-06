using Unions.Api.Contracts;

namespace Unions.Business.WithUnions;

// De mogelijke uitkomsten
public record NotFound(int Id);
public record ValidationFailed(string Message);
public record DuplicateEmail(string Email);
public record Deleted(int Id);

// Elke operatie declareert welke uitkomsten ze kan opleveren (C# 15 union types).
public union GetUserResult(UserResponseContract, NotFound);
public union CreateUserResult(UserResponseContract, ValidationFailed, DuplicateEmail);
public union UpdateUserResult(UserResponseContract, NotFound, ValidationFailed, DuplicateEmail);
public union DeleteUserResult(Deleted, NotFound);