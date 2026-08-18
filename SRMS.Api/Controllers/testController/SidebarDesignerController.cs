using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Context;

[ApiController]
[Route("api/sidebar-designer")]
public class SidebarDesignerController : AppControllerBase
{
    private readonly SRMSDbContext _context;

    public SidebarDesignerController(SRMSDbContext context) => _context = context;


    [HttpGet("design/{roleId}")]
    public IActionResult GetFullDesign(int roleId)
    {
        var groups = _context.Set<Group>()
            .Where(g => g.RoleId == roleId)
            .OrderBy(g => g.OrderIndex)
            .ToList();

        var rolePages = _context.Set<RoleCreatGroupPage>()
            .Where(rp => rp.RoleId == roleId)
            .ToList();

        var result = groups.Select(g => new {
            id = g.Id,
            titleEn = g.TitleEn,
            icon = g.Icon,
            pages = rolePages.Where(p => p.GroupId == g.Id).OrderBy(p => p.OrderIndex).ToList()
        });

        return Ok(result);
    }

    [HttpGet("available-pages")]
    public IActionResult GetAvailablePages() => Ok(_context.Set<Page>().ToList());

   
    [HttpGet("groups/{roleId}")]
    public IActionResult GetGroupsByRole(int roleId) =>
        Ok(_context.Set<Group>().Where(g => g.RoleId == roleId).OrderBy(g => g.OrderIndex).ToList());

    // 3. حفظ "مجموعة" جديدة (UL)
    [HttpPost("groups")]
    public async Task<IActionResult> CreateGroup([FromBody] Group group)
    {
        _context.Set<Group>().Add(group);
        await _context.SaveChangesAsync();
        return Ok(group);
    }

    // 4. إضافة صفحة إلى مجموعة (LI داخل UL)
    [HttpPost("assign-page")]
    public async Task<IActionResult> AssignPage([FromBody] RoleCreatGroupPage assignment)
    {
        // التحقق مما إذا كانت الصفحة موجودة مسبقاً لهذا الدور لتجنب التكرار
        var existing = _context.Set<RoleCreatGroupPage>()
            .FirstOrDefault(x => x.RoleId == assignment.RoleId && x.PageId == assignment.PageId && x.GroupId == assignment.GroupId);

        if (existing == null)
        {
            _context.Set<RoleCreatGroupPage>().Add(assignment);
            await _context.SaveChangesAsync();
        }
        return Ok();
    }
}