using System.Text;
using Microsoft.EntityFrameworkCore;
using PsychoTest.Models;

namespace PsychoTest.Data
{
    public record AsmInfo(Assessment A, int Questions, int Sections, int Minutes);
    public record CompScore(int SectionId, string Section, string Competency, int Raw, int Min, int Max, int Sten)
    {
        public string Level => Svc.Level(Sten);
    }
    public class ReportVm
    {
        public Assessment A = null!; public Participant P = null!;
        public List<Section> Sections = new(); public List<CompScore> Comps = new();
        public int Total, MaxTotal; public string Style = "Genuine"; public List<SectionRun> Runs = new();
    }

    public static class Svc
    {
        public static string NewKey() { const string c = "abcdefghijklmnopqrstuvwxyz0123456789"; return new string(Enumerable.Range(0, 10).Select(_ => c[Random.Shared.Next(c.Length)]).ToArray()); }
        public static string Dur(int min) => min >= 60 ? $"{min / 60}hr {min % 60}min" : $"{min}min";
        public static string LevelColor(string level) => level == "High" ? "#2e9d5b" : level == "Moderate" ? "#e0a526" : "#d64545";
        public static string Level(int sten) => sten <= 4 ? "Low" : sten <= 6 ? "Moderate" : "High";

        public static async Task<AsmInfo?> Info(AppDb db, string key, bool allowArchived = false)
        {
            var a = await db.Assessments.FirstOrDefaultAsync(x => x.Key == key);
            if (a == null || (a.IsArchived && !allowArchived)) return null;
            return await Info(db, a);
        }
        public static async Task<AsmInfo> Info(AppDb db, Assessment a)
        {
            var secs = await db.Sections.Where(s => s.AssessmentId == a.Id).ToListAsync();
            var ids = secs.Select(s => s.Id).ToList();
            var q = await db.Questions.CountAsync(x => ids.Contains(x.SectionId));
            return new AsmInfo(a, q, secs.Count, secs.Sum(s => s.Minutes) + a.BufferMin);
        }

        // ---------- status ----------
        public static string Status(Participant p) => p.Status == "InProgress" && p.LastSeen < DateTime.Now.AddMinutes(-3) ? "Disconnected" : p.Status;
        public static (string Label, string Color) Badge(string s) => s switch
        {
            "YetToStart" => ("Yet to start", "#1f7a5a"), "InProgress" => ("In progress", "#06b6d4"), "Disconnected" => ("Disconnected", "#111827"),
            "Blocked" => ("Blocked", "#dc2626"), "Completed" => ("Completed", "#16a34a"), "Stopped" => ("Assessment stopped", "#7c3aed"), _ => (s, "#6b7280")
        };
        public static void Complete(Participant p, string detail = "Participant completed assessment", string status = "Completed")
        {
            if (p.Status is "Completed" or "Blocked" or "Stopped") return;
            p.Status = status; p.Detail = detail; p.FinishedAt = DateTime.Now;
        }
        // Closes expired sections and completes the assessment when everything is finished
        public static async Task Sweep(AppDb db, Participant p)
        {
            if (p.Status != "InProgress") return;
            var secs = await db.Sections.Where(s => s.AssessmentId == p.AssessmentId).ToListAsync();
            var runs = await db.SectionRuns.Where(r => r.ParticipantId == p.Id).ToListAsync();
            foreach (var r in runs.Where(r => r.FinishedAt == null))
            {
                var s = secs.FirstOrDefault(x => x.Id == r.SectionId); if (s == null) continue;
                var end = r.StartedAt.AddMinutes(s.Minutes);
                if (DateTime.Now >= end) r.FinishedAt = end;
            }
            if (secs.Count > 0 && secs.All(s => runs.Any(r => r.SectionId == s.Id && r.FinishedAt != null))) Complete(p);
            await db.SaveChangesAsync();
        }
        public static async Task FinishRuns(AppDb db, int pid)
        {
            foreach (var r in await db.SectionRuns.Where(r => r.ParticipantId == pid && r.FinishedAt == null).ToListAsync()) r.FinishedAt = DateTime.Now;
        }

        // ---------- scoring (demo scoring: sten = 1..10 scaled from raw score) ----------
        static int[] Pts(Question q) => q.Points.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => int.TryParse(x.Trim(), out var v) ? v : 0).ToArray();
        public static int QMax(Question q) => q.Kind == "pair" ? 5 : Math.Max(0, Pts(q).DefaultIfEmpty(0).Max());
        public static int QMin(Question q) => q.Kind == "pair" ? 1 : 0;
        public static int QScore(Question q, int v)
        {
            if (v <= 0) return 0;
            if (q.Kind == "pair") return q.Reverse ? 6 - v : v;
            var p = Pts(q); return v - 1 < p.Length ? p[v - 1] : 0;
        }
        public static int Sten(int raw, int min, int max) => max <= min ? 1 : Math.Clamp((int)Math.Round(1 + 9.0 * (raw - min) / (max - min)), 1, 10);

        public static async Task<ReportVm> Report(AppDb db, Participant p)
        {
            var vm = new ReportVm { P = p, A = await db.Assessments.FirstAsync(a => a.Id == p.AssessmentId) };
            vm.Sections = await db.Sections.Where(s => s.AssessmentId == p.AssessmentId).OrderBy(s => s.Order).ToListAsync();
            var sids = vm.Sections.Select(s => s.Id).ToList();
            var qs = await db.Questions.Where(q => sids.Contains(q.SectionId)).OrderBy(q => q.Order).ToListAsync();
            var rep = (await db.Replies.Where(r => r.ParticipantId == p.Id).ToListAsync()).GroupBy(r => r.QuestionId).ToDictionary(g => g.Key, g => g.First().Value);
            vm.Runs = await db.SectionRuns.Where(r => r.ParticipantId == p.Id).OrderBy(r => r.StartedAt).ToListAsync();
            foreach (var s in vm.Sections)
                foreach (var g in qs.Where(q => q.SectionId == s.Id).GroupBy(q => q.Competency.Trim()).Where(g => g.Key != ""))
                {
                    int raw = 0, mn = 0, mx = 0;
                    foreach (var q in g)
                    {
                        var v = rep.GetValueOrDefault(q.Id);
                        raw += v > 0 ? QScore(q, v) : QMin(q); mn += QMin(q); mx += QMax(q);
                    }
                    vm.Comps.Add(new CompScore(s.Id, s.Name, g.Key, raw, mn, mx, Sten(raw, mn, mx)));
                }
            foreach (var q in qs) { vm.MaxTotal += QMax(q); var v = rep.GetValueOrDefault(q.Id); if (v > 0) vm.Total += QScore(q, v); }
            // response style (only for left/right statement questions)
            var pv = qs.Where(q => q.Kind == "pair" && rep.ContainsKey(q.Id)).Select(q => rep[q.Id]).ToList();
            if (pv.Count >= 10)
            {
                double n = pv.Count;
                if (pv.Count(v => v <= 2) / n > .95 || pv.Count(v => v >= 4) / n > .95) vm.Style = "Careless Responding";
                else if (pv.Count(v => v == 1 || v == 5) / n > .75) vm.Style = "Extreme Responding";
                else if (pv.Count(v => v == 3) / n > .30) vm.Style = "Central Tendency";
            }
            return vm;
        }
        public static string Recommend(IEnumerable<CompScore> c)
        {
            var l = c.ToList(); if (l.Count == 0) return "Not Available";
            var avg = l.Average(x => x.Sten); return avg >= 7 ? "Recommended" : avg >= 5 ? "Cautiously Recommended" : "Not Recommended";
        }

        // ---------- cleanup / copy ----------
        public static async Task DeleteParticipant(AppDb db, int pid, string? root = null)
        {
            await db.Replies.Where(r => r.ParticipantId == pid).ExecuteDeleteAsync();
            await db.SectionRuns.Where(r => r.ParticipantId == pid).ExecuteDeleteAsync();
            await db.ProctorEvents.Where(r => r.ParticipantId == pid).ExecuteDeleteAsync();
            await db.Participants.Where(p => p.Id == pid).ExecuteDeleteAsync();
            if (root != null) { var d = Path.Combine(root, "App_Data", "snaps", pid.ToString()); if (Directory.Exists(d)) try { Directory.Delete(d, true); } catch { } }
        }
        public static async Task ResetParticipant(AppDb db, Participant p)
        {
            await db.Replies.Where(r => r.ParticipantId == p.Id).ExecuteDeleteAsync();
            await db.SectionRuns.Where(r => r.ParticipantId == p.Id).ExecuteDeleteAsync();
            await db.ProctorEvents.Where(r => r.ParticipantId == p.Id).ExecuteDeleteAsync();
            p.Status = "YetToStart"; p.Detail = ""; p.StartedAt = null; p.FinishedAt = null; p.Violations = 0; p.ResultShared = false;
            await db.SaveChangesAsync();
        }
        public static async Task DeleteAssessment(AppDb db, int id, string? root = null)
        {
            foreach (var pid in await db.Participants.Where(p => p.AssessmentId == id).Select(p => p.Id).ToListAsync()) await DeleteParticipant(db, pid, root);
            var sids = await db.Sections.Where(s => s.AssessmentId == id).Select(s => s.Id).ToListAsync();
            await db.Questions.Where(q => sids.Contains(q.SectionId)).ExecuteDeleteAsync();
            await db.Sections.Where(s => s.AssessmentId == id).ExecuteDeleteAsync();
            await db.Assessments.Where(a => a.Id == id).ExecuteDeleteAsync();
        }
        public static async Task<int> Duplicate(AppDb db, int id)
        {
            var a = await db.Assessments.AsNoTracking().FirstAsync(x => x.Id == id);
            var n = new Assessment { Key = NewKey(), Name = a.Name + " (Copy)", Language = a.Language, Instructions = a.Instructions, Folder = a.Folder, MaxViolations = a.MaxViolations, ShowResult = a.ShowResult, BufferMin = a.BufferMin };
            db.Assessments.Add(n); await db.SaveChangesAsync();
            foreach (var s in await db.Sections.AsNoTracking().Where(s => s.AssessmentId == id).OrderBy(s => s.Order).ToListAsync())
            {
                var ns = new Section { AssessmentId = n.Id, Order = s.Order, Name = s.Name, Minutes = s.Minutes, Kind = s.Kind, Intro = s.Intro };
                db.Sections.Add(ns); await db.SaveChangesAsync();
                foreach (var q in await db.Questions.AsNoTracking().Where(q => q.SectionId == s.Id).OrderBy(q => q.Order).ToListAsync())
                    db.Questions.Add(new Question { SectionId = ns.Id, Order = q.Order, Kind = q.Kind, Text = q.Text, A = q.A, B = q.B, C = q.C, D = q.D, Points = q.Points, Competency = q.Competency, Reverse = q.Reverse });
                await db.SaveChangesAsync();
            }
            return n.Id;
        }

        // ---------- CSV (comma separated, quotes supported) ----------
        public static List<List<string>> Csv(string text)
        {
            var rows = new List<List<string>>(); var row = new List<string>(); var f = new StringBuilder(); bool q = false;
            if (text.Length > 0 && text[0] == '\uFEFF') text = text[1..];
            for (int i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (q) { if (c == '"') { if (i + 1 < text.Length && text[i + 1] == '"') { f.Append('"'); i++; } else q = false; } else f.Append(c); }
                else if (c == '"') q = true;
                else if (c == ',') { row.Add(f.ToString()); f.Clear(); }
                else if (c == '\n' || c == '\r') { if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++; row.Add(f.ToString()); f.Clear(); if (row.Any(x => x.Trim() != "")) rows.Add(row); row = new(); }
                else f.Append(c);
            }
            if (f.Length > 0 || row.Count > 0) { row.Add(f.ToString()); if (row.Any(x => x.Trim() != "")) rows.Add(row); }
            return rows;
        }
        public static string CsvCell(string? s) => "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
    }
}
