using HoangThaiDuong_2121050187_BaiThi.Data;
using HoangThaiDuong_2121050187_BaiThi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HoangThaiDuong_2121050187_BaiThi.Controllers;

public sealed class StudentsController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index()
    {
        var records = await dbContext.StudentLanguageRecords
            .AsNoTracking()
            .OrderBy(record => record.StudentCode)
            .ToListAsync();

        return Request.IsAjaxRequest()
            ? PartialView("_StudentRows", records)
            : View(records);
    }

    [HttpGet]
    public IActionResult Create() =>
        Request.IsAjaxRequest()
            ? FormPartial("Create", new StudentLanguageRecord())
            : NotFound();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentLanguageRecord record)
    {
        if (await dbContext.StudentLanguageRecords.AnyAsync(existing => existing.StudentCode == record.StudentCode))
        {
            ModelState.AddModelError(nameof(record.StudentCode), "Mã sinh viên này đã có trong danh sách.");
        }

        if (!ModelState.IsValid)
        {
            return Request.IsAjaxRequest()
                ? FormPartial("Create", record)
                : BadRequest(ModelState);
        }

        dbContext.StudentLanguageRecords.Add(record);
        await dbContext.SaveChangesAsync();
        return Request.IsAjaxRequest()
            ? Json(new { success = true, message = "Đã thêm hồ sơ chuẩn đầu ra ngoại ngữ." })
            : RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var record = await dbContext.StudentLanguageRecords.FindAsync(id);
        if (record is null)
        {
            return NotFound();
        }

        return Request.IsAjaxRequest()
            ? FormPartial("Edit", record)
            : NotFound();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentLanguageRecord record)
    {
        if (id != record.Id)
        {
            return NotFound();
        }

        var existing = await dbContext.StudentLanguageRecords.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        if (await dbContext.StudentLanguageRecords.AnyAsync(
                item => item.Id != id && item.StudentCode == record.StudentCode))
        {
            ModelState.AddModelError(nameof(record.StudentCode), "Mã sinh viên này đã có trong danh sách.");
        }

        if (!ModelState.IsValid)
        {
            return Request.IsAjaxRequest()
                ? FormPartial("Edit", record)
                : BadRequest(ModelState);
        }

        existing.StudentCode = record.StudentCode;
        existing.FullName = record.FullName;
        existing.ClassName = record.ClassName;
        existing.CourseName = record.CourseName;
        existing.Major = record.Major;
        existing.ForeignLanguage = record.ForeignLanguage;
        existing.CertificateType = record.CertificateType;
        existing.Score = record.Score;
        existing.RequiredScore = record.RequiredScore;
        existing.ExamDate = record.ExamDate;
        await dbContext.SaveChangesAsync();

        return Request.IsAjaxRequest()
            ? Json(new { success = true, message = "Đã cập nhật hồ sơ sinh viên." })
            : RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var record = await dbContext.StudentLanguageRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);
        if (record is null)
        {
            return NotFound();
        }

        return Request.IsAjaxRequest()
            ? PartialView("_DeleteModal", record)
            : NotFound();
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var record = await dbContext.StudentLanguageRecords.FindAsync(id);
        if (record is null)
        {
            return NotFound();
        }

        dbContext.StudentLanguageRecords.Remove(record);
        await dbContext.SaveChangesAsync();

        return Request.IsAjaxRequest()
            ? Json(new { success = true, message = "Đã xóa hồ sơ sinh viên." })
            : RedirectToAction(nameof(Index));
    }

    private PartialViewResult FormPartial(string action, StudentLanguageRecord record)
    {
        ViewData["FormAction"] = action;
        return PartialView("_StudentForm", record);
    }
}

internal static class AjaxRequestExtensions
{
    public static bool IsAjaxRequest(this HttpRequest request) =>
        string.Equals(request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
}
