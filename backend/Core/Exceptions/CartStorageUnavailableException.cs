namespace Core.Exceptions;

public sealed class CartStorageUnavailableException(string message) : Exception(message);
