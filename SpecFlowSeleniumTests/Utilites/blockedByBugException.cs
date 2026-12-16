// Thrown when a control the story needs is missing because of a filed bug. The message names the
// bug key. allureConfig.json lists this type under "failExceptions", so Allure reports the scenario
// as failed (a product defect) rather than broken (a test, locator or environment problem).
public class BlockedByBugException : Exception
{
    public BlockedByBugException(string message) : base(message)
    {
    }
}
