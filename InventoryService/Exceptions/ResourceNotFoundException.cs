namespace InventoryService.Exceptions;

public class ResourceNotFoundException(string message) : DomainException(message, 404, "NOT_FOUND_EXCEPTION");
