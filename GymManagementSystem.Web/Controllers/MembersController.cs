using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Web.ViewModels;
using GymManagementSystem.Web.Services.Interfaces;

namespace GymManagementSystem.Web.Controllers;

public class MembersController : Controller
{
    private readonly IMemberService _memberService;
    private readonly IAttachmentService _attachmentService;

    public MembersController(IMemberService memberService, IAttachmentService attachmentService)
    {
        _memberService = memberService;
        _attachmentService = attachmentService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var members = await _memberService.GetAllMembersAsync(ct);
        return View(members);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct = default)
    {
        var memberDetails = await _memberService.GetMemberWithMembershipsAsync(id, ct);
        if (memberDetails == null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));
        }
        return View(memberDetails);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateMemberViewModel newMember, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            return View(newMember);
        }

        var result = await _memberService.CreateMemberAsync(newMember, ct);
        if (!result)
        {
            ModelState.AddModelError(string.Empty, "Failed to create member. Please check the details and try again.");
            return View(newMember);
        }
        TempData["SuccessMessage"] = "Member created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
    {
        var member = await _memberService.GetMemberToUpdateAsync(id, ct);
        if (member == null)
        {
            TempData["ErrorMessage"] = "Member not found.";
            return RedirectToAction(nameof(Index));
        }
        return View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel updatedMember, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            return View(updatedMember);
        }

        var updateResult = await _memberService.UpdateMemberAsync(id, updatedMember, ct);
        if (!updateResult)
        {
            ModelState.AddModelError(string.Empty, "Failed to update member. Please check the details and try again.");
            return View(updatedMember);
        }
        TempData["SuccessMessage"] = "Member updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
    {
        var member = await _memberService.GetMemberWithMembershipsAsync(id, ct);
        if (member == null)
        {
            TempData["ErrorMessage"] = "Failed to delete member.";
            return RedirectToAction(nameof(Index));
        }
        return View(member);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
    {
        var deleteResult = await _memberService.DeleteMemberAsync(id, ct);
        if (!deleteResult)
        {
            TempData["ErrorMessage"] = "Failed to delete member. The member may have active memberships or does not exist.";
            return RedirectToAction(nameof(Index));
        }
        TempData["SuccessMessage"] = "Member deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ProfilePicture(int id, CancellationToken ct = default)
    {
        var profilePicture = await _memberService.GetMemberProfilePictureAsync(id, ct);
        if (string.IsNullOrEmpty(profilePicture))
        {
            return NotFound();
        }
        var fileStream = _attachmentService.GetFile(profilePicture, "ProfilePictures");
        if (fileStream == null)
        {
            return NotFound();
        }
        return File(fileStream.Value.fileStream ?? Stream.Null, fileStream.Value.contentType);
    }

}
