using Blogger.ViewModels.Role;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Blogger.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Blogger.Controllers
{
    public class RoleController : Controller
    {

        private readonly RoleManager<AplicationRole> _roleManager;

        private readonly UserManager<Users> _userManager;


        public RoleController(RoleManager<AplicationRole> roleManager, UserManager<Users> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }


        public async Task<IActionResult> List()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            return View(roles);
        }


        [HttpGet]
        public IActionResult AddRole()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]


        public async Task<IActionResult> AddRole(RoleviewM0del model)
        {
            if (ModelState.IsValid)
            {


                var role = new AplicationRole
                {
                    Name = model.RoleName,
                    Description = model.Description,





                };

                var result = await _roleManager.CreateAsync(role);

                if (result.Succeeded)
                {


                    return RedirectToAction(nameof(List));
                }

                foreach (var error in result.Errors)
                {

                    ModelState.AddModelError("", error.Description);

                }

                return View(model);

            }

            return View(model);
        }

        public async Task<IActionResult> EditRole(string id)
        {
            var role = await _roleManager.Roles.FirstOrDefaultAsync(x => x.Id == id);

            if (role == null)

                return NotFound("Role not found");

            var rolemodelview = new RoleviewM0del
            {
                RoleName = role.Name,
                RoleId = role.Id,
                Description = role.Description,

                Users = _userManager.GetUsersInRoleAsync(role.Name).Result.Select(x => x.Email).ToList()
            };

            return View(rolemodelview);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> EditRole(string id, RoleviewM0del model)
        {
            if (ModelState.IsValid)
            {

                var role = await _roleManager.Roles.FirstOrDefaultAsync(x => x.Id == id);

                if (role is not null)
                {
                    role.Name = model.RoleName;
                    role.Description = model.Description;

                    var result = await _roleManager.UpdateAsync(role);
                    if (result.Succeeded)
                    {


                        return RedirectToAction(nameof(List));
                    }

                    foreach (var error in result.Errors)
                    {

                        ModelState.AddModelError("", error.Description);


                    }
                    return View(model);


                }
                return NotFound("Role is not found");

            }

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteRole(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest("Role id is not found");
            var role = await _roleManager.FindByIdAsync(id);

            if (role != null)
            {


                await _roleManager.DeleteAsync(role);
                return RedirectToAction(nameof(List));
            }

            return NotFound("Role id is not found");
        }

        [HttpGet]

        public async Task<IActionResult> EditUserRole(string roleId)
        {

            if (string.IsNullOrWhiteSpace(roleId)) return BadRequest("Role id is not given");

            var role = await _roleManager.FindByIdAsync(roleId);

            ViewBag.RoleId = roleId;
            ViewBag.RoleName = role.Name;


            if (role != null)
            {


                var userRolemodelview = new List<UserRoleViewModel>();

                foreach (var user in _userManager.Users)
                {
                    var model = new UserRoleViewModel()
                    {

                        UserId = user.Id,
                        UserName = user.UserName,
                        Selected = await _userManager.IsInRoleAsync(user, role.Name) ? true : false

                    };

                    userRolemodelview.Add(model);
                }

                return View(userRolemodelview);
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> EditUserRole(string roleId, List<UserRoleViewModel> model)
        {

            if (string.IsNullOrWhiteSpace(roleId)) return BadRequest("Role id is not given");

            var role = await _roleManager.FindByIdAsync(roleId);

            var result = new IdentityResult();

            for (int i = 0; i < model.Count; i++)
            {


                var user = await _userManager.FindByIdAsync(model[i].UserId) ?? throw new NullReferenceException();
                if (model[i].Selected && !await _userManager.IsInRoleAsync(user, role.Name))
                {


                    result = await _userManager.AddToRoleAsync(user, role.Name);


                }

                else if (!model[i].Selected && await _userManager.IsInRoleAsync(user, role.Name))
                {

                    result = await _userManager.RemoveFromRoleAsync(user, role.Name);
                }


                else
                {
                    continue;
                }



            }


            if (result.Succeeded)
            {



                return RedirectToAction("EditRole", new { id = role.Id });

            }

            else
            {
                foreach (var error in result.Errors)
                {


                    ModelState.AddModelError("", error.Description);
                }

                return View(model);
            }
        }
    }
}
    
