using Microsoft.AspNetCore.Mvc;
using SecureApp.Models;
using System.Collections.Generic;

namespace SecureApp.Controllers
{
    public class CommentsController : Controller
    {
        private static List<Comment> _comments = new();

        [HttpGet]
        public IActionResult Create() => View(_comments);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(string text)
        {
            if (!string.IsNullOrEmpty(text))
                _comments.Add(new Comment { Text = text });

            return RedirectToAction("Create");
        }
    }
}
