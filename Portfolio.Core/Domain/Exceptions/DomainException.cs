namespace Portfolio.Core.Domain.Exceptions;

public abstract class DomainException(string message) : Exception(message);