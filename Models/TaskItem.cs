namespace DayFlow.Models;

public class TaskItem
{
    // 1. The ID is like a ticket number. The database needs it to keep track.
    public int Id { get; set; }

    // 2. This is for your "8-9", "9-10" time slots.
    public string TimeSlot { get; set; }

    // 3. This is what you actually want to do (e.g., "Learn C#").
    public string Activity { get; set; }

    // 4. This is the checkbox. True = Done, False = Not Done.
    public bool IsCompleted { get; set; }
}