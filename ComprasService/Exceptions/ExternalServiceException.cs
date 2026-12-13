namespace ComprasService.Exceptions;

public class ExternalServiceException(string message) : DomainException(message, 502, "EXTERNAL_SERVICE_EXCEPTION");
