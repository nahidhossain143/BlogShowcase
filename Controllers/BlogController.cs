using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using PortfolioBlogShowcase.Models;

namespace PortfolioBlogShowcase.Controllers
{
    public class BlogController : Controller
    {
        // Hard-coded sample posts (no DB)
        private static readonly List<BlogPost> Posts = new List<BlogPost>
        {
            new BlogPost {
                Id = 1,
                Title = "Building My First ASP.NET MVC Portfolio",
                Excerpt = "Step-by-step notes on creating a portfolio with ASP.NET MVC and session-backed blog/comments.",
                Content = "<p>I started this portfolio to practice ASP.NET MVC. In this write-up I explain the project structure, models, and how I show posts without a database.</p><p>Key takeaways: keep the views simple, validate inputs, and use session for temporary storage.</p>",
                PublishedOn = DateTime.Now.AddDays(-7)
            },
            new BlogPost {
                Id = 2,
                Title = "Designing a User-friendly Dark Theme",
                Excerpt = "Why dark themes are popular, accessibility tips, and implementation notes.",
                Content = "<p>Dark themes are more than colors — think contrast, indicators, and focus states. Use CSS variables and a toggle to support both themes.</p><p>Small animations and proper spacing make a UI feel polished.</p>",
                PublishedOn = DateTime.Now.AddDays(-4)
            },
            new BlogPost {
                Id = 3,
                Title = "Top Tips to Make a Portfolio Stand Out",
                Excerpt = "Structure projects, write clear descriptions, and show demos/screenshots.",
                Content = "<p>A good portfolio shows impact: short descriptions, technologies used, and links to live demos or repos. Keep content scannable.</p>",
                PublishedOn = DateTime.Now.AddDays(-2)
            },
            new BlogPost {
                Id = 4,
                Title = "Small UX details that improve impressions",
                Excerpt = "Micro-interactions, loading states, and accessible forms matter more than you think.",
                Content = "<p>Micro-interactions (hover, subtle motion), useful error messages, and quick feedback go a long way. They make your site feel trustworthy.</p>",
                PublishedOn = DateTime.Now.AddDays(-1)
            }
        };

        public ActionResult Index()
        {
            var ordered = Posts.OrderByDescending(p => p.PublishedOn).ToList();
            return View(ordered);
        }

        public ActionResult Details(int id)
        {
            var post = Posts.FirstOrDefault(p => p.Id == id);
            if (post == null) return HttpNotFound();

            var key = $"comments_for_post_{id}";
            var comments = Session[key] as List<Comment> ?? new List<Comment>();
            ViewBag.Comments = comments;

            ViewBag.CommentSuccess = TempData["CommentSuccess"] as string;
            ViewBag.CommentError = TempData["CommentError"] as string;

            return View(post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddComment(int id, string Name, string Body)
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Body))
            {
                TempData["CommentError"] = "Name and comment are required.";
                return RedirectToAction("Details", new { id = id });
            }

            var key = $"comments_for_post_{id}";
            var comments = Session[key] as List<Comment> ?? new List<Comment>();
            comments.Add(new Comment { Name = Name.Trim(), Body = Body.Trim(), PostedOn = DateTime.Now });
            Session[key] = comments;

            TempData["CommentSuccess"] = "Comment posted — thanks!";
            return RedirectToAction("Details", new { id = id });
        }
    }
}
