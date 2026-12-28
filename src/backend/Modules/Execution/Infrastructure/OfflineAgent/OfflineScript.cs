namespace OpenSDLC.Modules.Execution.Infrastructure.OfflineAgent;

/// <summary>What the offline agent says. The same input always gives the same text.</summary>
internal static class OfflineScript
{
    public const string Question = "Simulated question: how should the notifier recognise a repeated event?";

    /// <summary>A unified diff that makes a notifier send one message per event.</summary>
    public static string Patch { get; } =
        """
        --- a/notifier.js
        +++ b/notifier.js
        @@ -1,5 +1,9 @@
         const sent = [];
         
         export function deliver(event) {
        +  if (sent.includes(event.id)) {
        +    return;
        +  }
        +
           sent.push(event.id);
         }

        """.ReplaceLineEndings("\n");

    public static string FirstPlan(string objective) =>
        $"Simulated plan for: {objective}. Ignore an event that was already delivered.";

    public static string RevisedPlan(string objective, string answer) =>
        $"{FirstPlan(objective)} Follow the operator's answer: {answer}";
}
