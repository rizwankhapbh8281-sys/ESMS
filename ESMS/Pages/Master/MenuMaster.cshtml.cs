using ESMS.Interface;
using ESMS.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ESMS.Pages.Master
{
    public class MenuMasterModel : PageModel
    {
        public readonly IMasterService _MasterService;


        private UserManager<IdentityUser> _UserManager;
        public MenuMasterModel(IMasterService masterService, UserManager<IdentityUser> UserManager
            )
        {
            _MasterService = masterService;
            _UserManager = UserManager;
        }
        public string userId { get; set; }
        public string MenuName { get; set; }
        [BindProperty]
        public MenuMaster Menu { get; set; } = new();
        public List<MenuMaster> MenuList { get; set; } = new();

        public string value { get; set; } = "Save";

        [Parameter]
        public int Id { get; set; }
        public async Task OnGetAsync(int Id)
        {
            var user = _UserManager.GetUserId(User);


            MenuList = await _MasterService.GetMenu();
            Menu.created_by = user;
            if (Id > 0)
            {
                var countrydata = MenuList.Where(c => c.Menu_Id == Id).FirstOrDefault();
                if (countrydata != null)
                {
                    Menu = countrydata;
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

                if (Menu.Menu_Id == 0)
                {
                    var normalizedmenuName = Menu.Menu_Name.ToLower();
                    var getMenu = await _MasterService.GetMenu();
                    var newMenu = getMenu.Where(x => x.Menu_Name.ToLower() == normalizedmenuName).FirstOrDefault();
                    if (newMenu != null)
                    {

                    }
                    else
                    {
                        Menu.created_date = DateTime.Now;
                        Menu.created_by = user;
                        var data = await _MasterService.InsertMenu(Menu);


                    }
                }
                else
                {

                    Menu.modified_date = DateTime.Now;
                    Menu.modified_by = user;
                    var data = await _MasterService.UpdateMenu(Menu);

                }

            }

            return Redirect("/Menu");
        }
        public async Task<IActionResult> OnPostDelete(int Id)
        {
            //await GetMenupermission();
            var data = await _MasterService.DeleteMenu(Id);
            if (data.Succeeded)
            {
                //_notyfService.Success(data.Messages[0]);
            }
            else
            {
                //_notyfService.Error(data.Messages[0]);
            }
            return Redirect("/Menu");
        }
    }
}
