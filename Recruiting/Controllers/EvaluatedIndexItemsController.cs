using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Recruiting.Models;

namespace Recruiting.Controllers
{
    public class EvaluatedIndexItemsController : Controller
    {
        private RecruitingEntities1 db = new RecruitingEntities1();

        // GET: EvaluatedIndexItems
        public ActionResult Index()
        {
            var evaluatedIndexItems = db.EvaluatedIndexItems.Include(e => e.EvaluatedIndexes);
            return View(evaluatedIndexItems.ToList());
        }

        // GET: EvaluatedIndexItems/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EvaluatedIndexItems evaluatedIndexItems = db.EvaluatedIndexItems.Find(id);
            if (evaluatedIndexItems == null)
            {
                return HttpNotFound();
            }
            return View(evaluatedIndexItems);
        }

        // GET: EvaluatedIndexItems/Create
        public ActionResult Create()
        {
            ViewBag.IndexId = new SelectList(db.EvaluatedIndexes, "Id", "EvaluatedIndex");
            return View();
        }

        // POST: EvaluatedIndexItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Title,FaTitle,CreateDate,IsActive,IndexId")] EvaluatedIndexItems evaluatedIndexItems)
        {
            if (ModelState.IsValid)
            {
                db.EvaluatedIndexItems.Add(evaluatedIndexItems);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.IndexId = new SelectList(db.EvaluatedIndexes, "Id", "EvaluatedIndex", evaluatedIndexItems.IndexId);
            return View(evaluatedIndexItems);
        }

        // GET: EvaluatedIndexItems/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EvaluatedIndexItems evaluatedIndexItems = db.EvaluatedIndexItems.Find(id);
            if (evaluatedIndexItems == null)
            {
                return HttpNotFound();
            }
            ViewBag.IndexId = new SelectList(db.EvaluatedIndexes, "Id", "EvaluatedIndex", evaluatedIndexItems.IndexId);
            return View(evaluatedIndexItems);
        }

        // POST: EvaluatedIndexItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Title,FaTitle,CreateDate,IsActive,IndexId")] EvaluatedIndexItems evaluatedIndexItems)
        {
            if (ModelState.IsValid)
            {
                db.Entry(evaluatedIndexItems).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.IndexId = new SelectList(db.EvaluatedIndexes, "Id", "EvaluatedIndex", evaluatedIndexItems.IndexId);
            return View(evaluatedIndexItems);
        }

        // GET: EvaluatedIndexItems/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EvaluatedIndexItems evaluatedIndexItems = db.EvaluatedIndexItems.Find(id);
            if (evaluatedIndexItems == null)
            {
                return HttpNotFound();
            }
            return View(evaluatedIndexItems);
        }

        // POST: EvaluatedIndexItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            EvaluatedIndexItems evaluatedIndexItems = db.EvaluatedIndexItems.Find(id);
            db.EvaluatedIndexItems.Remove(evaluatedIndexItems);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
