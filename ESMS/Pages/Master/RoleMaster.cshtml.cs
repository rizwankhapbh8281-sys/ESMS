using System.Security.Cryptography;
using ESMS.Interface;
using ESMS.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ESMS.Pages.Master
{
    public class RoleMasterModel : PageModel
    {
        public readonly IMasterService _MasterService;


        private UserManager<IdentityUser> _UserManager;
        public RoleMasterModel(IMasterService masterService, UserManager<IdentityUser> UserManager
            )
        {
            _MasterService = masterService;
            _UserManager = UserManager;
        }
        public string userId { get; set; }
        public string SumMenuName { get; set; }
        [BindProperty]
        public RoleMaster role { get; set; } = new();
        public List<RoleMaster> roles { get; set; } = new();

        public string value { get; set; } = "Save";

        [Parameter]
        public int Id { get; set; }
        public async Task OnGetAsync(int Id)
        {
            var user = _UserManager.GetUserId(User);


            roles = await _MasterService.GetRole();
            role.created_by = user;
            if (Id > 0)
            {
                var rols = roles.Where(c => c.role_id == Id).FirstOrDefault();
                if (rols != null)
                {
                    role = rols;
                }
                value = "Update";
            }
        }
        //public async Task GetMenupermission()
        //{
        //    var UserName = "";
        //    var RoleName = "";
        //    var user = _UserManager.GetUserId(User);
        //    GetRoleByUserIDService obj = new GetRoleByUserIDService();
        //    var Roledt = obj.GetUsersRoleByUser(user);
        //    if (Roledt.Rows.Count > 0)
        //    {
        //        var RoleId = Roledt.Rows[0]["RoleId"].ToString();
        //        UserName = Roledt.Rows[0]["NormalizedUserName"].ToString();
        //        RoleName = Roledt.Rows[0]["NormalizedName"].ToString();
        //        if (RoleId != null)
        //        {
        //            userId = RoleId;
        //        }
        //        else
        //        {
        //            userId = user;
        //        }
        //    }
        //    else
        //    {
        //        userId = user;
        //    }
        //    string fullUrl = HttpContext.Request.Path.Value ?? "";
        //    string[] urlParts = fullUrl.TrimStart('/').Split('/');
        //    SumMenuName = urlParts[0];

        //    subMenus = await _MasterService.GetSubMenu();
        //    var submenu = subMenus.FirstOrDefault(x =>
        //        x.sub_menu_url.Equals(SumMenuName, StringComparison.OrdinalIgnoreCase));
        //    submenuId = submenu?.sub_menu_id ?? 0;
        //    if (UserName == "ADMIN" || RoleName == "ADMINISTRATOR")
        //    {
        //        Permission = new MenuPermission
        //        {
        //            IsCreated = true,
        //            IsEdit = true,
        //            IsDeleted = true,
        //            IsPrint = true,
        //        };
        //    }
        //    else
        //    {
        //        Permission = await _userPrivilegesRepository.GetUserPermission(userId, submenuId)
        //        ?? new MenuPermission
        //        {
        //            IsCreated = false,
        //            IsEdit = false,
        //            IsDeleted = false,
        //            IsPrint = false,

        //        };
        //    }

        //}
        public async Task<IActionResult> OnPostAsync()
        {

            var user = _UserManager.GetUserId(User);

            if (ModelState.IsValid)
            {

                if (role.role_id == 0)
                {
                    var normalizedRoleName = role.role_name.ToLower();
                    var getrole = await _MasterService.GetRole();
                    var newrole = getrole.Where(x => x.role_name.ToLower() == normalizedRoleName).FirstOrDefault();
                    if (newrole!= null)
                    {

                    }
                    else
                    {
                        role.created_date = DateTime.Now;
                        role.created_by = user;
                        var data = await _MasterService.InsertRole(role);


                    }
                }
                else
                {

                    role.modified_date = DateTime.Now;
                    role.modified_by = user;
                    var data = await _MasterService.UpdateRole(role);

                }

            }

            return Redirect("/Role");
        }
        public async Task<IActionResult> OnPostDelete(int Id)
        {
            //await GetMenupermission();
            var data = await _MasterService.DeleteRole(Id);
            if (data.Succeeded)
            {
                //_notyfService.Success(data.Messages[0]);
            }
            else
            {
                //_notyfService.Error(data.Messages[0]);
            }
            return Redirect("/Role");
        }
    }
}
