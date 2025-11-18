using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Web_353501_Slusar.UI.Models;
using Web_353501_Slusar.UI.Data;

namespace Web_353501_Slusar.UI.Controllers
{
	[Route("Labs")] 
	public class LabsController : Controller
	{
		private readonly AppDbContext _db;
		public LabsController(AppDbContext db)
		{
			_db = db;
		}

		// GET /Labs or /Labs/Index
		[HttpGet("")]
		[HttpGet("Index")] 
		public IActionResult Index()
		{
			return RedirectToAction("Lab", new { id = 2 });
		}

		// GET /Labs/{id}
		[HttpGet("{id:int}")]
		public IActionResult Lab(int id)
		{
			// Only Lab 2 is available. Any other id redirects to Lab 2.
			if (id != 2)
			{
				return RedirectToAction("Lab", new { id = 2 });
			}

			ViewBag.LabNumber = 2;
			ViewData["Header"] = "Лабораторная работа №2";

			// Build A..E items (элементы 0..4)
			var items = Enumerable.Range(0, 5)
				.Select((n, idx) => new { Id = idx, Name = $"{(char)('A' + idx)}. элемент {n} списка" })
				.ToList();
			var select = new SelectList(items, "Id", "Name", 0);
			return View("Lab2", select);
		}

		// POST /Labs/{id}
		[HttpPost("{id:int}")]
		public IActionResult LabPost(int id)
		{
			// Only Lab 2 is supported for POST as well
			if (id != 2)
			{
				return RedirectToAction("LabPost", new { id = 2 });
			}

			ViewBag.LabNumber = 2;

			var form = Request.Form;
			ViewBag.Submitted = true;
			ViewBag.Login = form["login"].ToString();
			ViewData["Header"] = "Лабораторная работа №2";

			int selectedId = int.TryParse(form["listId"], out var parsed) ? parsed : 0;
			string selectedName = $"{(char)('A' + selectedId)}. элемент {selectedId} списка";

			// Save submission
			_db.Submissions.Add(new Submission
			{
				LabNumber = 2,
				Checkbox1 = form.ContainsKey("checkbox1"),
				Checkbox2 = form.ContainsKey("checkbox2"),
				Radio = int.TryParse(form["radio"], out var r2) ? r2 : null,
				Login = form["login"].ToString(),
				Password = form["password"].ToString(),
				SelectValue = selectedName
			});
			_db.SaveChanges();

			// rebuild select list
			var items = Enumerable.Range(0, 5)
				.Select((n, idx) => new { Id = idx, Name = $"{(char)('A' + idx)}. элемент {n} списка" })
				.ToList();
			var select = new SelectList(items, "Id", "Name", selectedId);
			return View("Lab2", select);
		}
	}
}


