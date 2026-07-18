// 18 - Attribute example
[AttributeUsage(AttributeTargets.Class)]
public class AuditAttribute : Attribute { }

[Audit]
public class TicketService { }
