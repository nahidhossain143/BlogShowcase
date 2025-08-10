using System;
using System.Collections.Generic;
using System.Web.Mvc;
using PortfolioBlogShowcase.Models;

namespace PortfolioBlogShowcase.Controllers
{
    public class ContactController : Controller
    {
        private const string SessionKey = "contact_messages";

        // GET: Contact
        public ActionResult Index()
        {
            // show success message after PRG if present
            ViewBag.Success = TempData["ContactSuccess"] as string;
            return View(new ContactMessage());
        }

        // POST: Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ContactMessage model)
        {
            if (!ModelState.IsValid)
            {
                // show validation errors
                return View(model);
            }

            var list = Session[SessionKey] as List<ContactMessage> ?? new List<ContactMessage>();
            model.SentOn = DateTime.Now;
            list.Add(model);
            Session[SessionKey] = list;

            TempData["ContactSuccess"] = "Thanks — your message has been received!";
            return RedirectToAction("Index"); // PRG
        }

        // Optional: admin view to list messages
        public ActionResult Messages()
        {
            var list = Session[SessionKey] as List<ContactMessage> ?? new List<ContactMessage>();
            return View(list);
        }
    }
}
