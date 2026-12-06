namespace Unions.Business.WithExceptions;

// Elk "unhappy path" is een eigen exception-type.
// Niks in de signatuur van een methode vertelt de oproeper welke van deze kunnen gegooid worden!

public class UserNotFoundException(int id) : Exception($"User {id} not found.");

public class DuplicateEmailException(string email) : Exception($"Email '{email}' is already in use.");

public class UserValidationException(string message) : Exception(message);
