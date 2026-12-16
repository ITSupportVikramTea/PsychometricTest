using Microsoft.EntityFrameworkCore;
using PsychoTest.Models;

namespace PsychoTest.Data
{
    public record SecDto(int SectionId);
    public record AnsDto(int QuestionId, int Value);
    public record EvtDto(string Type, bool Counts);
    public record SnapDto(string Image);

    // Candidate side endpoints (identified by the "pt" cookie set at registration)

    // 
    public static class Api
    {
        public static async Task<Participant?> Me(AppDb db, HttpContext c)
        {
            var t = c.Request.Cookies["pt"]; if (string.IsNullOrEmpty(t)) return null;
            return await db.Participants.FirstOrDefaultAsync(p => p.Token == t);
        }
        static bool Active(Participant p) => p.Status is "YetToStart" or "InProgress";

        public static void Map(WebApplication app)
        {
            app.MapPost("/api/c/start", async (AppDb db, HttpContext c, SecDto d) =>
            {
                var p = await Me(db, c); if (p == null) return Results.Unauthorized();
                await Svc.Sweep(db, p); if (!Active(p)) return Results.BadRequest();
                var s = await db.Sections.FirstOrDefaultAsync(x => x.Id == d.SectionId && x.AssessmentId == p.AssessmentId); if (s == null) return Results.BadRequest();
                var runs = await db.SectionRuns.Where(r => r.ParticipantId == p.Id).ToListAsync();
                var run = runs.FirstOrDefault(r => r.SectionId == s.Id);
                if (run == null)
                {
                    if (runs.Any(r => r.FinishedAt == null)) return Results.Conflict();
                    run = new SectionRun { ParticipantId = p.Id, SectionId = s.Id }; db.SectionRuns.Add(run);
                }
                else if (run.FinishedAt != null) return Results.BadRequest();
                if (p.Status == "YetToStart") { p.Status = "InProgress"; p.StartedAt = DateTime.Now; }
                p.LastSeen = DateTime.Now; await db.SaveChangesAsync();
                return Results.Json(new { left = Math.Max(0, (int)(s.Minutes * 60 - (DateTime.Now - run.StartedAt).TotalSeconds)) });
            });

            app.MapPost("/api/c/answer", async (AppDb db, HttpContext c, AnsDto d) =>
            {
                var p = await Me(db, c); if (p == null || p.Status != "InProgress") return Results.BadRequest();
                var q = await db.Questions.FindAsync(d.QuestionId); if (q == null) return Results.BadRequest();
                var s = await db.Sections.FirstOrDefaultAsync(x => x.Id == q.SectionId && x.AssessmentId == p.AssessmentId); if (s == null) return Results.BadRequest();
                var run = await db.SectionRuns.FirstOrDefaultAsync(r => r.ParticipantId == p.Id && r.SectionId == s.Id && r.FinishedAt == null);
                if (run == null || DateTime.Now > run.StartedAt.AddMinutes(s.Minutes).AddSeconds(5)) return Results.BadRequest();
                if (d.Value < 0 || d.Value > (q.Kind == "pair" ? 5 : 4)) return Results.BadRequest();
                var ex = await db.Replies.FirstOrDefaultAsync(x => x.ParticipantId == p.Id && x.QuestionId == q.Id);
                if (d.Value == 0) { if (ex != null) db.Replies.Remove(ex); }
                else if (ex == null) db.Replies.Add(new Reply { ParticipantId = p.Id, QuestionId = q.Id, Value = d.Value }); else ex.Value = d.Value;
                p.LastSeen = DateTime.Now; await db.SaveChangesAsync();
                return Results.Ok();
            });

            app.MapPost("/api/c/endsection", async (AppDb db, HttpContext c, SecDto d) =>
            {
                var p = await Me(db, c); if (p == null || p.Status != "InProgress") return Results.BadRequest();
                var run = await db.SectionRuns.FirstOrDefaultAsync(r => r.ParticipantId == p.Id && r.SectionId == d.SectionId && r.FinishedAt == null);
                if (run != null) run.FinishedAt = DateTime.Now;
                await db.SaveChangesAsync();
                var secs = await db.Sections.Where(s => s.AssessmentId == p.AssessmentId).Select(s => s.Id).ToListAsync();
                var fin = await db.SectionRuns.Where(r => r.ParticipantId == p.Id && r.FinishedAt != null).Select(r => r.SectionId).ToListAsync();
                if (secs.All(fin.Contains)) Svc.Complete(p);
                p.LastSeen = DateTime.Now; await db.SaveChangesAsync();
                return Results.Json(new { done = p.Status != "InProgress" });
            });

            app.MapPost("/api/c/end", async (AppDb db, HttpContext c) =>
            {
                var p = await Me(db, c); if (p == null) return Results.BadRequest();
                if (p.Status is "YetToStart" or "InProgress") { await Svc.FinishRuns(db, p.Id); Svc.Complete(p); await db.SaveChangesAsync(); }
                return Results.Ok();
            });

            app.MapPost("/api/c/ping", async (AppDb db, HttpContext c) =>
            {
                var p = await Me(db, c); if (p == null) return Results.Unauthorized();
                p.LastSeen = DateTime.Now; await db.SaveChangesAsync(); await Svc.Sweep(db, p);
                return Results.Json(new { status = p.Status });
            });

            // Proctoring: events (tab switch, fullscreen exit, ...)
            app.MapPost("/proctor/event", async (AppDb db, HttpContext c, EvtDto d) =>
            {
                var p = await Me(db, c); if (p == null || p.Status != "InProgress") return Results.BadRequest();
                db.ProctorEvents.Add(new ProctorEvent { ParticipantId = p.Id, Type = d.Type.Length > 40 ? d.Type[..40] : d.Type });
                if (d.Counts) p.Violations++;
                var max = await db.Assessments.Where(a => a.Id == p.AssessmentId).Select(a => a.MaxViolations).FirstAsync();
                var over = d.Counts && max > 0 && p.Violations >= max;
                if (over) { await Svc.FinishRuns(db, p.Id); Svc.Complete(p, "Auto-submitted: warning limit reached"); }
                await db.SaveChangesAsync();
                return Results.Json(new { violations = p.Violations, terminated = over });
            });

            // Proctoring: camera snapshot (App_Data/snaps/<participantId>/)
            app.MapPost("/proctor/snap", async (AppDb db, HttpContext c, IWebHostEnvironment env, SnapDto d) =>
            {
                var p = await Me(db, c); var i = d.Image.IndexOf(',');
                if (p == null || p.Status != "InProgress" || i < 0 || d.Image.Length > 400_000) return Results.BadRequest();
                var dir = Path.Combine(env.ContentRootPath, "App_Data", "snaps", p.Id.ToString());
                Directory.CreateDirectory(dir);
                await File.WriteAllBytesAsync(Path.Combine(dir, DateTime.Now.Ticks + ".jpg"), Convert.FromBase64String(d.Image[(i + 1)..]));
                return Results.Ok();
            });

            // Admin: view snapshot
            app.MapGet("/admin/snap/{pid:int}/{file}", (int pid, string file, IWebHostEnvironment env) =>
            {
                var path = Path.Combine(env.ContentRootPath, "App_Data", "snaps", pid.ToString(), Path.GetFileName(file));
                return File.Exists(path) ? Results.File(path, "image/jpeg") : Results.NotFound();
            }).RequireAuthorization("AdminOnly");
        }
    }
}

/*
 Technology stack
Area	Choice
Framework	                               ASP.NET Core Razor Pages on .NET 8 (C#)
Database	                              SQL Server Express with EF Core 8.0.10 (code-first, database VikramAssessment, auto-created on first run)
Candidate screens                         Razor Pages (Welcome, System Check, Registration, Exam, Done), Bootstrap 5.3.3, Bootstrap Icons, vanilla JavaScript
Admin screens	                          Razor Pages (Assessments, Composition, Share, Results, Proctor, Settings, Reports), Bootstrap 5
API	ASP.NET Core                          minimal API endpoints (/api/c/..., /proctor/...), JSON via System.Text.Json
Authentication	                          Cookie authentication with an Admin role policy, and ASP.NET Core PasswordHasher
Login security	                          Email, password and OTP;  OTP sent by SMTP, or shown on screen if SMTP is not set
Proctoring	                              WebRTC camera (getUserMedia) with periodic snapshots, Fullscreen API, Page Visibility API, copy/paste/right-click blocking, and a warning limit that auto-submits
Auto-save	                             Each answer is saved to the server through a fetch POST, with section timers
Reports	Printable                        HTML report that can be saved as PDF from the browser
Import / export	                         CSV question import (with template) and Excel/CSV result export
Fonts	                                 Google Fonts (Inter, Noto Sans Devanagari for Hindi)
Languages	                             English and Hindi

 */