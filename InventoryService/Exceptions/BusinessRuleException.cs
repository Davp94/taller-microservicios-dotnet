namespace InventoryService.Exceptions;

public class BusinessRuleException(string message) : DomainException(message, 422, "BUSINESS_RULE_EXCEPTION");
