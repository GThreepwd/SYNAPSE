namespace SYNAPSE.Models;

public sealed record AiMessage(
   AiRole Role,
   string Content
 );
