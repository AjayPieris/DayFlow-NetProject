using Microsoft.AspNetCore.Mvc;
using DayFlow.Data;   // Needed to talk to the Database
using DayFlow.Models; // Needed to understand what a "TaskItem" is
using System.Linq;    // Needed to sort lists

namespace DayFlow.Controllers;

public class TaskController : Controller
{
    private readonly ApplicationDbContext _context;

    // The Constructor: This is where the Controller asks for the "Phone" (Database connection)
    public TaskController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Task
    // This function runs when you open the "/Task" page
    public IActionResult Index()
    {
        // 1. Go to the database (_context)
        // 2. Grab all TaskItems (.TaskItems)
        // 3. Turn them into a list (.ToList())
        var allTasks = _context.TaskItems.ToList();

        // 4. Send that list to the View (The screen)
        return View(allTasks);
    }
    // GET: /Task/Create
    // This just shows the empty form
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Task/Create
    // This runs when you click the "Save" button
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(TaskItem task)
    {
        // 1. Check if the data is valid (e.g., is the name empty?)
        if (ModelState.IsValid)
        {
            // 2. Add the new task to the "staging area"
            _context.Add(task);
            
            // 3. actually save changes to the Database
            _context.SaveChanges();
            
            // 4. Send the user back to the list so they can see it!
            return RedirectToAction(nameof(Index));
        }
        
        // If something was wrong, show the form again
        return View(task);
    }

    // GET: /Task/Edit/5
    public IActionResult Edit(int? id)
    {
        if (id == null)
        {
            return NotFound(); // Safety check: Did they provide an ID?
        }

        // Find the task in the database by ID
        var task = _context.TaskItems.Find(id);

        if (task == null)
        {
            return NotFound(); // Safety check: Does the task actually exist?
        }

        // Send the found task to the view
        return View(task);

    }

    // POST: /Task/Edit/5
    // This runs when you click "Save Changes"
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, TaskItem task)
    {
        // 1. Security Check: Does the ID in the URL match the ID in the form?
        if (id != task.Id)
        {
            return NotFound();
        }

        // 2. Is the data valid? (e.g. not empty)
        if (ModelState.IsValid)
        {
            // 3. Tell the database: "Update this existing row"
            _context.Update(task);
            
            // 4. Save the changes to Neon
            _context.SaveChanges();
            
            // 5. Go back to the main list
            return RedirectToAction(nameof(Index));
        }
        
        // If something failed, show the form again
        return View(task);
    }

    // GET: /Task/Delete/5
    public IActionResult Delete(int? id)
    {
        if (id == null) return NotFound();

        var task = _context.TaskItems.Find(id);
        if (task == null) return NotFound();

        return View(task);
    }
    // POST: /Task/Delete/5
    // Note: The ActionName is "DeleteConfirmed" to match the form
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var task = _context.TaskItems.Find(id);
        
        if (task != null)
        {
            _context.TaskItems.Remove(task); // Delete it
            _context.SaveChanges();          // Save to Neon
        }
        
        return RedirectToAction(nameof(Index));
    }
}